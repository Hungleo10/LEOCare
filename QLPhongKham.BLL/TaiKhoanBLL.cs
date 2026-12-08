using QLPhongKham.DAL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.BLL
{
    public enum KetQuaTraCuuTaiKhoan
    {
        LoiTruyVan,
        KhongTonTai,
        BiKhoa,
        DangHoatDong
    }

    public sealed class TaiKhoanPhien
    {
        internal TaiKhoanPhien(TaiKhoanDTO taiKhoan)
        {
            MaTaiKhoan = taiKhoan.MaTaiKhoan;
            TenDangNhap = taiKhoan.TenDangNhap;
            VaiTro = taiKhoan.VaiTro;
            PhienBanPhien = taiKhoan.PhienBanPhien;
        }

        public int MaTaiKhoan { get; private set; }
        public string TenDangNhap { get; private set; }
        public string VaiTro { get; private set; }
        public long PhienBanPhien { get; private set; }
    }

    public class TaiKhoanBLL
    {
        private TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();
        private const int SoVongPbkdf2 = 600000;
        private const int DoDaiSaltMoi = 16;
        private const int DoDaiHash = 32;
        private static readonly string TienToSaltPbkdf2 =
            "pbkdf2-sha256$v1$" + SoVongPbkdf2.ToString(CultureInfo.InvariantCulture) + "$";

        // Băm giả cố định để đường đăng nhập không tồn tại/không đủ điều kiện
        // vẫn chạy PBKDF2 tương đương, giảm lệch thời gian.
        private static readonly TaiKhoanDTO TaiKhoanGiaLap = new TaiKhoanDTO
        {
            MatKhauHash = new string('0', DoDaiHash * 2),
            Salt = TienToSaltPbkdf2 + "AAAAAAAAAAAAAAAAAAAAAA"
        };

        private const int SoLanSaiDangNhapToiDa = 5;
        private const int SoLanYeuCauIpToiDa = 30;
        private const int SoBoDemDangNhapToiDa = 20000;
        private static readonly TimeSpan CuaSoSaiDangNhap = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan CuaSoYeuCauIp = TimeSpan.FromMinutes(1);
        private static readonly TimeSpan KhoaTamDangNhap = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan KhoaTamIp = TimeSpan.FromMinutes(1);
        private static readonly object KhoaBoDemDangNhap = new object();
        private static readonly Dictionary<string, BoDemDangNhap> CacBoDemDangNhap =
            new Dictionary<string, BoDemDangNhap>(StringComparer.Ordinal);
        private static DateTime LanDonDepBoDem = DateTime.MinValue;

        private sealed class BoDemDangNhap
        {
            internal int SoLan;
            internal DateTime HetHan;
            internal DateTime KhoaDen;
        }

        // 1. Đăng nhập
        public TaiKhoanDTO DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)
                || string.IsNullOrEmpty(matKhau))
            {
                return null;
            }

            tenDangNhap = tenDangNhap.Trim();
            TaiKhoanDTO taiKhoanDaDoc = null;
            // Nếu ghi nâng cấp bị tranh chấp, xác minh lại tối đa một lần.
            for (int lan = 0; lan < 2; lan++)
            {
                TaiKhoanDTO tk = taiKhoanDAL.LayTheoTenDangNhap(tenDangNhap);
                if (tk == null || !tk.TrangThai || !LaVaiTroDangNhap(tk.VaiTro))
                {
                    ChayXacMinhGia(matKhau);
                    return null;
                }

                if (taiKhoanDaDoc != null &&
                    (tk.MaTaiKhoan != taiKhoanDaDoc.MaTaiKhoan ||
                     tk.PhienBanPhien != taiKhoanDaDoc.PhienBanPhien ||
                     !string.Equals(tk.VaiTro, taiKhoanDaDoc.VaiTro, StringComparison.Ordinal)))
                {
                    return null;
                }

                if (!XacMinhMatKhau(matKhau, tk, out bool dungThuatToanCu))
                    return null;
                if (!dungThuatToanCu)
                    return tk;

                TaoThongTinMatKhau(matKhau, out string hashMoi, out string saltMoi);
                if (taiKhoanDAL.NangCapMatKhau(tk, hashMoi, saltMoi))
                {
                    tk.MatKhauHash = hashMoi;
                    tk.Salt = saltMoi;
                    return tk;
                }

                taiKhoanDaDoc = tk;
            }

            return null;
        }

        public TaiKhoanPhien DangNhapChoPhien(string tenDangNhap, string matKhau)
        {
            return DangNhapChoPhien(tenDangNhap, matKhau, null);
        }

        public TaiKhoanPhien DangNhapChoPhien(
            string tenDangNhap, string matKhau, string diaChiIP)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
                return null;

            string tenChuan = ChuanHoaKhoaDangNhap(tenDangNhap, 100);
            string ipChuan = ChuanHoaKhoaDangNhap(diaChiIP, 64);

            if (string.IsNullOrEmpty(tenChuan))
                return null;

            if (string.IsNullOrEmpty(ipChuan))
                ipChuan = "khong-ro";

            // Chặn trước khi chạm tới PBKDF2.
            if (!ChoPhepDangNhap(ipChuan, tenChuan))
                return null;

            if (string.IsNullOrEmpty(matKhau))
            {
                GhiNhanDangNhapThatBai(ipChuan, tenChuan);
                return null;
            }

            TaiKhoanDTO taiKhoan = DangNhap(tenDangNhap, matKhau);

            if (taiKhoan == null)
            {
                GhiNhanDangNhapThatBai(ipChuan, tenChuan);
                return null;
            }

            GhiNhanDangNhapThanhCong(ipChuan, tenChuan);
            return new TaiKhoanPhien(taiKhoan);
        }

        private static string ChuanHoaKhoaDangNhap(string giaTri, int doDaiToiDa)
        {
            string chuan = (giaTri ?? "").Trim().ToLowerInvariant();
            return chuan.Length <= doDaiToiDa
                ? chuan
                : chuan.Substring(0, doDaiToiDa);
        }

        private static bool LaVaiTroDangNhap(string vaiTro)
        {
            return vaiTro == "Admin" ||
                vaiTro == "BacSi" ||
                vaiTro == "BenhNhan";
        }

        private static void ChayXacMinhGia(string matKhau)
        {
            // Chạy cùng nhánh PBKDF2 + so sánh constant-time như tài khoản thật.
            XacMinhMatKhau(matKhau ?? "", TaiKhoanGiaLap, out _);
        }

        private static bool ChoPhepDangNhap(string ip, string tenDangNhap)
        {
            DateTime now = DateTime.UtcNow;
            string khoaIp = "ip:" + ip;
            string khoaCap = "cap:" + ip + "|" + tenDangNhap;

            lock (KhoaBoDemDangNhap)
            {
                DonDepBoDemDangNhap(now);

                BoDemDangNhap boIp = LayHoacTaoBoDem(khoaIp, now, CuaSoYeuCauIp);
                if (boIp.KhoaDen > now)
                    return false;

                if (boIp.SoLan >= SoLanYeuCauIpToiDa)
                {
                    KhoaTamBoDem(boIp, now, KhoaTamIp);
                    return false;
                }

                boIp.SoLan++;

                BoDemDangNhap boCap = LayHoacTaoBoDem(khoaCap, now, CuaSoSaiDangNhap);
                if (boCap.KhoaDen > now)
                    return false;

                if (boCap.SoLan >= SoLanSaiDangNhapToiDa)
                {
                    KhoaTamBoDem(boCap, now, KhoaTamDangNhap);
                    return false;
                }

                return true;
            }
        }

        private static void GhiNhanDangNhapThatBai(string ip, string tenDangNhap)
        {
            DateTime now = DateTime.UtcNow;
            string khoaCap = "cap:" + ip + "|" + tenDangNhap;

            lock (KhoaBoDemDangNhap)
            {
                DonDepBoDemDangNhap(now);

                BoDemDangNhap bo = LayHoacTaoBoDem(khoaCap, now, CuaSoSaiDangNhap);
                if (bo.KhoaDen > now)
                    return;

                bo.SoLan++;

                if (bo.SoLan >= SoLanSaiDangNhapToiDa)
                    KhoaTamBoDem(bo, now, KhoaTamDangNhap);
            }
        }

        private static void GhiNhanDangNhapThanhCong(string ip, string tenDangNhap)
        {
            string khoaCap = "cap:" + ip + "|" + tenDangNhap;

            lock (KhoaBoDemDangNhap)
            {
                if (CacBoDemDangNhap.TryGetValue(khoaCap, out BoDemDangNhap bo))
                {
                    bo.SoLan = 0;
                    bo.KhoaDen = DateTime.MinValue;
                }
            }
        }

        private static BoDemDangNhap LayHoacTaoBoDem(
            string khoa, DateTime now, TimeSpan cuaSo)
        {
            if (CacBoDemDangNhap.TryGetValue(khoa, out BoDemDangNhap bo) &&
                (bo.KhoaDen > now || bo.HetHan > now))
            {
                return bo;
            }

            if (bo != null)
                CacBoDemDangNhap.Remove(khoa);

            if (CacBoDemDangNhap.Count >= SoBoDemDangNhapToiDa)
            {
                XoaBoDemHetHan(now);

                if (CacBoDemDangNhap.Count >= SoBoDemDangNhapToiDa)
                    GiamKichThuocBoDemDangNhap();
            }

            bo = new BoDemDangNhap
            {
                HetHan = now.Add(cuaSo),
                KhoaDen = DateTime.MinValue
            };
            CacBoDemDangNhap[khoa] = bo;
            return bo;
        }

        private static void KhoaTamBoDem(
            BoDemDangNhap bo, DateTime now, TimeSpan thoiGian)
        {
            bo.SoLan = 0;
            bo.KhoaDen = now.Add(thoiGian);
            bo.HetHan = bo.KhoaDen;
        }

        private static void DonDepBoDemDangNhap(DateTime now)
        {
            if (now < LanDonDepBoDem)
                return;

            LanDonDepBoDem = now.AddMinutes(1);
            XoaBoDemHetHan(now);
        }

        private static void XoaBoDemHetHan(DateTime now)
        {
            var canXoa = new List<string>();

            foreach (var cap in CacBoDemDangNhap)
            {
                if (cap.Value.HetHan <= now && cap.Value.KhoaDen <= now)
                    canXoa.Add(cap.Key);
            }

            foreach (string khoa in canXoa)
                CacBoDemDangNhap.Remove(khoa);
        }

        private static void GiamKichThuocBoDemDangNhap()
        {
            var danhSach = new List<KeyValuePair<string, BoDemDangNhap>>(
                CacBoDemDangNhap);
            danhSach.Sort((a, b) => a.Value.HetHan.CompareTo(b.Value.HetHan));

            int soCanXoa = Math.Max(1, danhSach.Count / 10);

            for (int i = 0; i < soCanXoa && i < danhSach.Count; i++)
                CacBoDemDangNhap.Remove(danhSach[i].Key);
        }

        // Giữ API tạo salt và băm SHA-256 cũ cho các caller hiện hữu.
        public static string TaoSalt()
        {
            byte[] salt = new byte[32];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return BitConverter.ToString(salt).Replace("-", "");
        }

        public static string BamMatKhau(string matKhau, string salt)
        {
            return MaHoaHex(BamSha256Cu(matKhau, salt));
        }

        private static byte[] BamSha256Cu(string matKhau, string salt)
        {
            using (SHA256 sha = SHA256.Create())
                return sha.ComputeHash(Encoding.UTF8.GetBytes(salt + matKhau));
        }

        private static byte[] BamPbkdf2(string matKhau, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(matKhau, salt, SoVongPbkdf2, HashAlgorithmName.SHA256))
                return pbkdf2.GetBytes(DoDaiHash);
        }

        private static void TaoThongTinMatKhau(string matKhau, out string matKhauHash, out string salt)
        {
            var saltMoi = new byte[DoDaiSaltMoi];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(saltMoi);

            salt = TienToSaltPbkdf2 + MaHoaBase64Url(saltMoi);
            matKhauHash = MaHoaHex(BamPbkdf2(matKhau, saltMoi));
        }

        private static bool XacMinhMatKhau(string matKhau, TaiKhoanDTO taiKhoan, out bool dungThuatToanCu)
        {
            dungThuatToanCu = false;
            string salt = taiKhoan.Salt;
            if (string.IsNullOrEmpty(salt) || !ThuDocHash(taiKhoan.MatKhauHash, out byte[] hashDaLuu))
                return false;

            byte[] hashThucTe;
            if (salt.StartsWith(TienToSaltPbkdf2, StringComparison.Ordinal))
            {
                if (!ThuDocSaltPbkdf2(salt.Substring(TienToSaltPbkdf2.Length), out byte[] saltPbkdf2))
                    return false;

                hashThucTe = BamPbkdf2(matKhau, saltPbkdf2);
            }
            else
            {
                // Salt có thẻ hoặc dấu hiệu PBKDF2 sai định dạng không được thử bằng SHA-256.
                if (salt.IndexOf('$') >= 0 || salt.StartsWith("pbkdf2", StringComparison.OrdinalIgnoreCase))
                    return false;

                dungThuatToanCu = true;
                hashThucTe = BamSha256Cu(matKhau, salt);
            }

            // Hai hash có sẵn cùng độ dài; không dừng ở byte khác đầu tiên.
            int khacNhau = 0;
            for (int i = 0; i < DoDaiHash; i++)
                khacNhau |= hashThucTe[i] ^ hashDaLuu[i];

            return khacNhau == 0;
        }

        private static bool ThuDocSaltPbkdf2(string giaTri, out byte[] salt)
        {
            salt = null;
            // 16 byte ở dạng Base64url không padding chiếm đúng 22 ký tự.
            if (giaTri.Length != 22)
                return false;
            try
            {
                salt = Convert.FromBase64String(giaTri.Replace('-', '+').Replace('_', '/') + "==");
                return salt.Length == DoDaiSaltMoi &&
                    string.Equals(giaTri, MaHoaBase64Url(salt), StringComparison.Ordinal);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static string MaHoaBase64Url(byte[] duLieu)
        {
            return Convert.ToBase64String(duLieu).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }

        private static string MaHoaHex(byte[] duLieu)
        {
            return BitConverter.ToString(duLieu).Replace("-", "").ToLowerInvariant();
        }

        private static bool ThuDocHash(string giaTri, out byte[] hash)
        {
            hash = null;
            if (giaTri == null || giaTri.Length != DoDaiHash * 2)
                return false;

            hash = new byte[DoDaiHash];
            for (int i = 0; i < hash.Length; i++)
            {
                int cao = DocKyTuHex(giaTri[i * 2]);
                int thap = DocKyTuHex(giaTri[i * 2 + 1]);
                if (cao < 0 || thap < 0)
                    return false;
                hash[i] = (byte)((cao << 4) | thap);
            }
            return true;
        }

        private static int DocKyTuHex(char kyTu)
        {
            if (kyTu >= '0' && kyTu <= '9')
                return kyTu - '0';
            if (kyTu >= 'a' && kyTu <= 'f')
                return kyTu - 'a' + 10;
            if (kyTu >= 'A' && kyTu <= 'F')
                return kyTu - 'A' + 10;
            return -1;
        }

        // 4. Tạo tài khoản
        public bool TaoTaiKhoan(
            string tenDangNhap,
            string matKhau,
            string vaiTro)
        {
            return TaoTaiKhoan(tenDangNhap, matKhau, vaiTro, null);
        }

        public bool TaoTaiKhoanChoAdmin(
            int maAdmin, string tenDangNhap, string matKhau, string vaiTro)
        {
            return TaoTaiKhoan(tenDangNhap, matKhau, vaiTro, maAdmin);
        }

        private bool TaoTaiKhoan(
            string tenDangNhap, string matKhau, string vaiTro, int? maAdmin)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap)
                || string.IsNullOrWhiteSpace(matKhau)
                || string.IsNullOrWhiteSpace(vaiTro))
            {
                return false;
            }

            if (tenDangNhap.Trim().Length > 50
                || matKhau.Length < 8)
            {
                return false;
            }

            // Tài khoản bệnh nhân chỉ được tạo khi tạo hoặc liên kết hồ sơ.
            if (vaiTro != "BacSi")
                return false;

            if (!maAdmin.HasValue && taiKhoanDAL.TonTaiTenDangNhap(tenDangNhap.Trim()))
                return false;

            TaoThongTinMatKhau(matKhau, out string matKhauHash, out string salt);

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap.Trim(),
                MatKhauHash = matKhauHash,
                Salt = salt,
                VaiTro = vaiTro,
                TrangThai = true
            };

            return maAdmin.HasValue
                ? taiKhoanDAL.ThemTaiKhoanChoAdmin(maAdmin.Value, tk)
                : taiKhoanDAL.ThemTaiKhoan(tk);
        }

        // 5. Lấy danh sách tài khoản
        public List<TaiKhoanDTO> LayDanhSach()
        {
            return taiKhoanDAL.LayDanhSach();
        }

        // 6. Tìm kiếm tài khoản
        public List<TaiKhoanDTO> TimKiem(string tuKhoa)
        {
            if (string.IsNullOrWhiteSpace(tuKhoa))
                return taiKhoanDAL.LayDanhSach();

            return taiKhoanDAL.TimKiem(tuKhoa.Trim());
        }

        // 7. Cập nhật vai trò
        public bool CapNhatVaiTro(int maTaiKhoan, string vaiTro)
        {
            if (maTaiKhoan <= 0)
                return false;

            // Chỉ cho phép hai vai trò này được cập nhật
            if (vaiTro != "BacSi" && vaiTro != "BenhNhan")
                return false;

            TaiKhoanDTO tk = LayTheoMaTaiKhoan(maTaiKhoan);

            if (tk == null || tk.VaiTro == "Admin")
                return false;

            return taiKhoanDAL.CapNhatVaiTro(maTaiKhoan, vaiTro);
        }

        // 8. Khóa hoặc mở khóa tài khoản
        public bool CapNhatTrangThai(
            int maTaiKhoan,
            bool trangThai,
            int maTaiKhoanDangDangNhap)
        {
            if (maTaiKhoan <= 0)
                return false;

            // Không cho phép tự khóa tài khoản đang đăng nhập
            if (!trangThai && maTaiKhoan == maTaiKhoanDangDangNhap)
                return false;

            TaiKhoanDTO tk = LayTheoMaTaiKhoan(maTaiKhoan);

            if (tk == null || tk.VaiTro == "Admin")
                return false;

            return taiKhoanDAL.CapNhatTrangThai(maTaiKhoan, trangThai);
        }

        public bool CapNhatTrangThaiChoAdmin(int maAdmin, int maTaiKhoan, bool trangThai)
        {
            if (maTaiKhoan <= 0 || (!trangThai && maTaiKhoan == maAdmin))
                return false;

            return taiKhoanDAL.CapNhatTrangThaiChoAdmin(maAdmin, maTaiKhoan, trangThai);
        }

        // 9. Đổi mật khẩu
        public bool DoiMatKhau(int maTaiKhoan, string matKhauMoi)
        {
            if (maTaiKhoan <= 0
                || string.IsNullOrWhiteSpace(matKhauMoi)
                || matKhauMoi.Length < 8)
            {
                return false;
            }

            TaiKhoanDTO tk = LayTheoMaTaiKhoan(maTaiKhoan);

            if (tk == null)
                return false;

            TaoThongTinMatKhau(matKhauMoi, out string matKhauHash, out string salt);

            return taiKhoanDAL.DoiMatKhau(
                maTaiKhoan,
                matKhauHash,
                salt);
        }

        // 10. Lấy tài khoản theo mã
        private TaiKhoanDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            return taiKhoanDAL.LayThongTinTaiKhoan(maTaiKhoan);
        }

        public KetQuaTraCuuTaiKhoan TraCuuTaiKhoanPhien(
            int maTaiKhoan, out TaiKhoanPhien taiKhoanPhien)
        {
            taiKhoanPhien = null;
            TaiKhoanDTO taiKhoan;

            try
            {
                taiKhoan = LayTheoMaTaiKhoan(maTaiKhoan);
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi tra cứu tài khoản phiên. Loại lỗi: {0}", ex.GetType().Name);
                return KetQuaTraCuuTaiKhoan.LoiTruyVan;
            }

            if (taiKhoan == null)
                return KetQuaTraCuuTaiKhoan.KhongTonTai;

            if (!taiKhoan.TrangThai)
                return KetQuaTraCuuTaiKhoan.BiKhoa;

            taiKhoanPhien = new TaiKhoanPhien(taiKhoan);
            return KetQuaTraCuuTaiKhoan.DangHoatDong;
        }


        // 11. Đăng ký tài khoản bệnh nhân
        public bool DangKyBenhNhan(
            string tenDangNhap,
            string matKhau,
            string xacNhanMatKhau,
            BenhNhanDTO bn)
        {
            // 1. Kiểm tra thông tin bắt buộc
            if (string.IsNullOrWhiteSpace(tenDangNhap)
                || string.IsNullOrWhiteSpace(matKhau)
                || string.IsNullOrWhiteSpace(xacNhanMatKhau)
                || !BenhNhanBLL.ChuanHoaHoSo(bn)
                || string.IsNullOrWhiteSpace(bn.Email))
            {
                return false;
            }

            tenDangNhap = tenDangNhap.Trim();
            bn.HoTen = bn.HoTen.Trim();

            // 2. Kiểm tra độ dài tên đăng nhập
            if (tenDangNhap.Length > 50)
                return false;

            // 3. Kiểm tra mật khẩu
            if (matKhau.Length < 8)
                return false;

            // 4. Kiểm tra xác nhận mật khẩu
            if (matKhau != xacNhanMatKhau)
                return false;

            // 5. Kiểm tra tên đăng nhập đã tồn tại
            if (taiKhoanDAL.TonTaiTenDangNhap(tenDangNhap))
                return false;

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                bn.Email, 0))
            {
                return false;
            }

            // 6. Tạo Salt và băm mật khẩu
            TaoThongTinMatKhau(matKhau, out string matKhauHash, out string salt);

            // 7. Tạo đối tượng tài khoản
            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap,
                MatKhauHash = matKhauHash,
                Salt = salt,
                VaiTro = "BenhNhan",
                TrangThai = true
            };

            // 8. Gọi DAL thêm tài khoản và hồ sơ bệnh nhân
            return taiKhoanDAL.ThemTaiKhoanVaHoSoBenhNhan(tk, bn);
        }

        public bool DangKyBenhNhanChoXacMinh(
            string tenDangNhap,
            string matKhau,
            string xacNhanMatKhau,
            BenhNhanDTO bn,
            out int maTaiKhoan,
            out int maBenhNhan)
        {
            maTaiKhoan = 0;
            maBenhNhan = 0;

            if (string.IsNullOrWhiteSpace(tenDangNhap)
                || string.IsNullOrWhiteSpace(matKhau)
                || string.IsNullOrWhiteSpace(xacNhanMatKhau)
                || !BenhNhanBLL.ChuanHoaHoSo(bn)
                || string.IsNullOrWhiteSpace(bn.Email))
            {
                return false;
            }

            tenDangNhap = tenDangNhap.Trim();
            bn.HoTen = bn.HoTen.Trim();

            if (tenDangNhap.Length > 50 || matKhau.Length < 8)
                return false;

            if (!string.Equals(
                matKhau,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                return false;
            }

            if (taiKhoanDAL.TonTaiTenDangNhap(tenDangNhap))
                return false;

            if (taiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                bn.Email, 0))
            {
                return false;
            }

            TaoThongTinMatKhau(matKhau, out string matKhauHash, out string salt);

            TaiKhoanDTO tk = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap,
                MatKhauHash = matKhauHash,
                Salt = salt,
                VaiTro = "BenhNhan",
                TrangThai = false
            };

            return taiKhoanDAL.ThemTaiKhoanVaHoSoBenhNhanChoXacMinh(
                tk, bn, out maTaiKhoan, out maBenhNhan);
        }

        public bool CapTaiKhoanChoBacSi(
            int maBacSi,
            string tenDangNhap,
            string matKhau)
        {
            return CapTaiKhoanChoBacSi(maBacSi, tenDangNhap, matKhau, null);
        }

        public bool CapTaiKhoanBacSiChoAdmin(
            int maAdmin, int maBacSi, string tenDangNhap, string matKhau)
        {
            return CapTaiKhoanChoBacSi(maBacSi, tenDangNhap, matKhau, maAdmin);
        }

        public bool CapTaiKhoanBenhNhanChoAdmin(
            int maAdmin, int maBenhNhan, string tenDangNhap, string matKhau)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            if (maBenhNhan <= 0 || tenDangNhap.Length == 0 || tenDangNhap.Length > 50 ||
                string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 8)
                return false;

            TaoThongTinMatKhau(matKhau, out string matKhauHash, out string salt);
            var taiKhoan = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap,
                MatKhauHash = matKhauHash,
                Salt = salt,
                VaiTro = "BenhNhan",
                TrangThai = true
            };

            return taiKhoanDAL.CapTaiKhoanBenhNhanChoAdmin(maAdmin, maBenhNhan, taiKhoan);
        }

        private bool CapTaiKhoanChoBacSi(
            int maBacSi, string tenDangNhap, string matKhau, int? maAdmin)
        {
            // 1. Kiểm tra mã bác sĩ
            if (maBacSi <= 0)
                return false;

            // 2. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(tenDangNhap)
                || string.IsNullOrWhiteSpace(matKhau))
            {
                return false;
            }

            tenDangNhap = tenDangNhap.Trim();

            // 3. Kiểm tra độ dài
            if (tenDangNhap.Length > 50
                || matKhau.Length < 8)
            {
                return false;
            }

            // 4. Tạo Salt và băm mật khẩu
            TaoThongTinMatKhau(matKhau, out string matKhauHash, out string salt);

            // 5. Tạo đối tượng tài khoản bác sĩ
            TaiKhoanDTO taiKhoan = new TaiKhoanDTO
            {
                TenDangNhap = tenDangNhap,
                MatKhauHash = matKhauHash,
                Salt = salt,
                VaiTro = "BacSi",
                TrangThai = true
            };

            // 6. Gọi DAL để tạo và liên kết tài khoản
            return maAdmin.HasValue
                ? taiKhoanDAL.CapTaiKhoanBacSiChoAdmin(maAdmin.Value, maBacSi, taiKhoan)
                : taiKhoanDAL.CapTaiKhoanChoBacSi(maBacSi, taiKhoan);
        }


        public bool XoaTaiKhoan(int maTaiKhoan)
        {
            if (maTaiKhoan <= 0)
                return false;

            return taiKhoanDAL.XoaTaiKhoan(maTaiKhoan);
        }

        public bool XoaTaiKhoanChoAdmin(int maAdmin, int maTaiKhoan)
        {
            return maTaiKhoan > 0 && taiKhoanDAL.XoaTaiKhoanChoAdmin(maAdmin, maTaiKhoan);
        }

        public bool CapNhatThongTinTaiKhoan(
            int maTaiKhoan,
            string tenDangNhap,
            string matKhauMoi)
        {
            return CapNhatThongTinTaiKhoan(maTaiKhoan, tenDangNhap, matKhauMoi, null);
        }

        public bool CapNhatThongTinTaiKhoanChoAdmin(
            int maAdmin, int maTaiKhoan, string tenDangNhap, string matKhauMoi)
        {
            return CapNhatThongTinTaiKhoan(maTaiKhoan, tenDangNhap, matKhauMoi, maAdmin);
        }

        private bool CapNhatThongTinTaiKhoan(
            int maTaiKhoan, string tenDangNhap, string matKhauMoi, int? maAdmin)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();

            if (maTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(tenDangNhap))
            {
                return false;
            }

            if (!maAdmin.HasValue)
            {
                TaiKhoanDTO taiKhoan = LayTheoMaTaiKhoan(maTaiKhoan);
                if (taiKhoan == null ||
                    (taiKhoan.VaiTro != "BacSi" && taiKhoan.VaiTro != "BenhNhan"))
                    return false;
            }

            string matKhauHash = null;
            string salt = null;

            // Chỉ đổi mật khẩu nếu Admin nhập mật khẩu mới
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                if (matKhauMoi.Length < 8)
                    return false;

                TaoThongTinMatKhau(matKhauMoi, out matKhauHash, out salt);
            }

            return maAdmin.HasValue
                ? taiKhoanDAL.CapNhatThongTinTaiKhoanChoAdmin(
                    maAdmin.Value, maTaiKhoan, tenDangNhap, matKhauHash, salt)
                : taiKhoanDAL.CapNhatThongTinTaiKhoan(maTaiKhoan, tenDangNhap, matKhauHash, salt);
        }
        public bool DoiMatKhauChoBacSi(
            int maTaiKhoan,
            string matKhauCu,
            string matKhauMoi,
            string xacNhanMatKhau,
            out string thongBao)
        {
            thongBao = "";

            // 1. Kiểm tra mã tài khoản
            if (maTaiKhoan <= 0)
            {
                thongBao = "Phiên đăng nhập không hợp lệ.";
                return false;
            }

            // 2. Kiểm tra thông tin bắt buộc
            if (string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ thông tin.";
                return false;
            }

            // 3. Kiểm tra độ dài mật khẩu mới
            if (matKhauMoi.Length < 8 ||
                matKhauMoi.Length > 128)
            {
                thongBao = "Mật khẩu mới phải từ 8 đến 128 ký tự.";
                return false;
            }

            // 4. Kiểm tra xác nhận mật khẩu
            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                thongBao = "Xác nhận mật khẩu không trùng khớp.";
                return false;
            }

            // 5. Lấy tài khoản từ SQL Server
            TaiKhoanDTO tk =
                taiKhoanDAL.LayTheoMaTaiKhoan(maTaiKhoan);

            // 6. Kiểm tra quyền và trạng thái tài khoản
            if (tk == null ||
                tk.VaiTro != "BacSi" ||
                !tk.TrangThai)
            {
                thongBao = "Tài khoản không hợp lệ hoặc đã bị khóa.";
                return false;
            }

            // 7. Kiểm tra dữ liệu mật khẩu hiện tại
            if (string.IsNullOrWhiteSpace(tk.MatKhauHash) ||
                string.IsNullOrWhiteSpace(tk.Salt))
            {
                thongBao = "Thông tin mật khẩu không hợp lệ.";
                return false;
            }

            if (!XacMinhMatKhau(matKhauCu, tk, out _))
            {
                thongBao = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            // 10. Không cho phép sử dụng lại mật khẩu hiện tại
            if (string.Equals(
                matKhauCu,
                matKhauMoi,
                StringComparison.Ordinal))
            {
                thongBao = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return false;
            }

            TaoThongTinMatKhau(matKhauMoi, out string matKhauHashMoi, out string saltMoi);

            // 13. Gọi DAL cập nhật mật khẩu
            bool ketQua = taiKhoanDAL.DoiMatKhauChoBacSi(
                maTaiKhoan,
                tk.MatKhauHash,
                tk.Salt,
                matKhauHashMoi,
                saltMoi);

            if (!ketQua)
            {
                thongBao = "Không thể cập nhật mật khẩu. " +
                           "Vui lòng thử lại.";

                return false;
            }

            // 14. Đổi mật khẩu thành công
            thongBao = "Đổi mật khẩu thành công!";

            return true;
        }

        // Đổi mật khẩu cho Admin/Bệnh nhân với phiên bản phiên đã xác thực.
        // Không dùng phiên bản vừa đọc từ DB thay cho phiên bản của phiên đăng nhập.
        public bool DoiMatKhauTuXacNhan(
            int maTaiKhoan,
            string vaiTro,
            long phienBanPhienPhien,
            string matKhauCu,
            string matKhauMoi,
            string xacNhanMatKhau,
            out string thongBao)
        {
            thongBao = "";

            if (maTaiKhoan <= 0 || !LaVaiTroDoiMatKhau(vaiTro) ||
                phienBanPhienPhien < 0)
            {
                thongBao = "Phiên đăng nhập không hợp lệ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauCu) ||
                string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ thông tin.";
                return false;
            }

            // Không Trim và không cắt ngắn mật khẩu.
            if (matKhauMoi.Length < 8 || matKhauMoi.Length > 128)
            {
                thongBao = "Mật khẩu mới phải từ 8 đến 128 ký tự.";
                return false;
            }

            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                thongBao = "Xác nhận mật khẩu không trùng khớp.";
                return false;
            }

            TaiKhoanDTO tk =
                taiKhoanDAL.LayTheoMaTaiKhoan(maTaiKhoan);

            if (tk == null ||
                !tk.TrangThai ||
                !string.Equals(tk.VaiTro, vaiTro, StringComparison.Ordinal))
            {
                thongBao = "Tài khoản không hợp lệ hoặc đã bị khóa.";
                return false;
            }

            // Phiên đã xác thực phải khớp phiên bản hiện tại trong DB.
            if (tk.PhienBanPhien != phienBanPhienPhien)
            {
                thongBao = "Phiên đăng nhập đã thay đổi. Vui lòng đăng nhập lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(tk.MatKhauHash) ||
                string.IsNullOrWhiteSpace(tk.Salt))
            {
                thongBao = "Thông tin mật khẩu không hợp lệ.";
                return false;
            }

            if (!XacMinhMatKhau(matKhauCu, tk, out _))
            {
                thongBao = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            if (string.Equals(
                matKhauCu,
                matKhauMoi,
                StringComparison.Ordinal))
            {
                thongBao = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return false;
            }

            TaoThongTinMatKhau(
                matKhauMoi,
                out string matKhauHashMoi,
                out string saltMoi);

            bool ketQua = taiKhoanDAL.DoiMatKhauTuXacNhan(
                maTaiKhoan,
                vaiTro,
                phienBanPhienPhien,
                tk.MatKhauHash,
                tk.Salt,
                matKhauHashMoi,
                saltMoi);

            if (!ketQua)
            {
                thongBao = "Không thể cập nhật mật khẩu. " +
                    "Hồ sơ liên kết hoặc phiên đăng nhập có thể đã thay đổi; " +
                    "vui lòng đăng nhập lại.";
                return false;
            }

            thongBao = "Đổi mật khẩu thành công!";
            return true;
        }

        public bool DatLaiMatKhauBangOTP(
            Guid maYeuCau,
            int maTaiKhoan,
            int maBenhNhan,
            string emailNhan,
            long phienBanPhien,
            string matKhauMoi,
            string xacNhanMatKhau,
            out string thongBao)
        {
            thongBao = "";

            emailNhan = (emailNhan ?? "").Trim();

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                maBenhNhan <= 0 ||
                phienBanPhien < 0 ||
                string.IsNullOrWhiteSpace(emailNhan))
            {
                thongBao = "Phiên đặt lại mật khẩu không hợp lệ. Vui lòng thực hiện lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ mật khẩu mới và xác nhận.";
                return false;
            }

            // Không Trim và không cắt ngắn mật khẩu.
            if (matKhauMoi.Length < 8 || matKhauMoi.Length > 128)
            {
                thongBao = "Mật khẩu mới phải từ 8 đến 128 ký tự.";
                return false;
            }

            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                thongBao = "Xác nhận mật khẩu không trùng khớp.";
                return false;
            }

            TaoThongTinMatKhau(
                matKhauMoi,
                out string matKhauHash,
                out string salt);

            string maLoi;

            bool ketQua = taiKhoanDAL.DatLaiMatKhauBangOTP(
                maYeuCau,
                maTaiKhoan,
                maBenhNhan,
                emailNhan,
                phienBanPhien,
                matKhauHash,
                salt,
                out maLoi);

            if (!ketQua)
            {
                Trace.TraceWarning(
                    "LEOCare ResetPassword: DatLaiMatKhauBangOTP=false; MaLoi={0}",
                    maLoi);

                thongBao = "Không thể đặt lại mật khẩu. Phiên đặt lại có thể đã hết hạn " +
                    "hoặc đã được sử dụng. Vui lòng thực hiện lại quy trình.";
                return false;
            }

            thongBao = "Đặt lại mật khẩu thành công.";
            return true;
        }

        private static bool LaVaiTroDoiMatKhau(string vaiTro)
        {
            return vaiTro == "Admin" ||
                vaiTro == "BacSi" ||
                vaiTro == "BenhNhan";
        }

        // Snapshot chỉ dùng nội bộ cho LEOCare.AdminRecovery.
        // Không đưa hash/salt ra Console.
        public sealed class AdminRecoverySnapshot
        {
            internal AdminRecoverySnapshot(
                int maTaiKhoan,
                string tenDangNhap,
                long phienBanPhien,
                string matKhauHash,
                string salt)
            {
                MaTaiKhoan = maTaiKhoan;
                TenDangNhap = tenDangNhap;
                PhienBanPhien = phienBanPhien;
                MatKhauHash = matKhauHash;
                Salt = salt;
            }

            internal int MaTaiKhoan { get; }
            public string TenDangNhap { get; }
            internal long PhienBanPhien { get; }
            internal string MatKhauHash { get; }
            internal string Salt { get; }
        }

        // Chỉ dùng cho công cụ LEOCare.AdminRecovery.
        public bool LaySnapshotAdminKhoiPhuc(
            string tenDangNhap,
            out AdminRecoverySnapshot snapshot,
            out string thongBao)
        {
            snapshot = null;
            thongBao = "";

            tenDangNhap = (tenDangNhap ?? "").Trim();

            if (tenDangNhap.Length == 0 || tenDangNhap.Length > 50)
            {
                thongBao = "Tên đăng nhập không hợp lệ.";
                return false;
            }

            TaiKhoanDTO tk =
                taiKhoanDAL.LayTheoTenDangNhap(tenDangNhap);

            if (tk == null ||
                !tk.TrangThai ||
                !string.Equals(tk.VaiTro, "Admin", StringComparison.Ordinal) ||
                tk.MaTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(tk.MatKhauHash) ||
                string.IsNullOrWhiteSpace(tk.Salt))
            {
                thongBao = "Không tìm thấy tài khoản Admin đang hoạt động " +
                    "hoặc tài khoản không đủ điều kiện.";
                return false;
            }

            snapshot = new AdminRecoverySnapshot(
                tk.MaTaiKhoan,
                tk.TenDangNhap,
                tk.PhienBanPhien,
                tk.MatKhauHash,
                tk.Salt);

            thongBao = "Tài khoản Admin hợp lệ.";
            return true;
        }

        // Chỉ dùng cho công cụ LEOCare.AdminRecovery.
        // Không đọc lại snapshot và không tự retry.
        public bool DatLaiMatKhauAdmin(
            AdminRecoverySnapshot snapshot,
            string matKhauMoi,
            string xacNhanMatKhau,
            out string thongBao)
        {
            thongBao = "";

            if (snapshot == null ||
                snapshot.MaTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(snapshot.TenDangNhap) ||
                snapshot.PhienBanPhien < 0 ||
                string.IsNullOrWhiteSpace(snapshot.MatKhauHash) ||
                string.IsNullOrWhiteSpace(snapshot.Salt))
            {
                thongBao = "Thông tin tài khoản không hợp lệ. " +
                    "Vui lòng chạy lại công cụ.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ mật khẩu mới và xác nhận.";
                return false;
            }

            // Không Trim và không cắt ngắn mật khẩu.
            if (matKhauMoi.Length < 12 || matKhauMoi.Length > 128)
            {
                thongBao = "Mật khẩu Admin phải từ 12 đến 128 ký tự.";
                return false;
            }

            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                thongBao = "Xác nhận mật khẩu không trùng khớp.";
                return false;
            }

            TaoThongTinMatKhau(
                matKhauMoi,
                out string matKhauHashMoi,
                out string saltMoi);

            bool ketQua = taiKhoanDAL.DatLaiMatKhauAdmin(
                snapshot.MaTaiKhoan,
                snapshot.TenDangNhap,
                snapshot.PhienBanPhien,
                snapshot.MatKhauHash,
                snapshot.Salt,
                matKhauHashMoi,
                saltMoi);

            if (!ketQua)
            {
                thongBao = "Không thể đặt lại mật khẩu: tài khoản đã thay đổi " +
                    "hoặc không còn đủ điều kiện. Không có thay đổi nào được ghi.";
                return false;
            }

            thongBao = "Đặt lại mật khẩu Admin thành công. " +
                "Tất cả phiên đăng nhập cũ đã bị vô hiệu hóa.";
            return true;
        }

        // Chỉ dùng nội bộ cho luồng đổi email bệnh nhân.
        internal bool KiemTraMatKhauVaTraSnapshot(
            int maTaiKhoan,
            string matKhau,
            long phienBanPhienPhien,
            out TaiKhoanDTO snapshot,
            out string thongBao)
        {
            return KiemTraMatKhauVaTraSnapshot(
                maTaiKhoan,
                "BenhNhan",
                matKhau,
                phienBanPhienPhien,
                out snapshot,
                out thongBao);
        }

        internal bool KiemTraMatKhauVaTraSnapshot(
            int maTaiKhoan,
            string vaiTroMongDoi,
            string matKhau,
            long phienBanPhienPhien,
            out TaiKhoanDTO snapshot,
            out string thongBao)
        {
            snapshot = null;
            thongBao = "";

            if (maTaiKhoan <= 0 || string.IsNullOrEmpty(matKhau))
            {
                thongBao = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            TaiKhoanDTO tk = taiKhoanDAL.LayTheoMaTaiKhoan(maTaiKhoan);

            if (tk == null ||
                !tk.TrangThai ||
                !string.Equals(tk.VaiTro, vaiTroMongDoi, StringComparison.Ordinal) ||
                tk.PhienBanPhien != phienBanPhienPhien)
            {
                thongBao = "Phiên đăng nhập đã thay đổi. Vui lòng đăng nhập lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(tk.MatKhauHash) ||
                string.IsNullOrWhiteSpace(tk.Salt))
            {
                thongBao = "Thông tin mật khẩu không hợp lệ.";
                return false;
            }

            if (!XacMinhMatKhau(matKhau, tk, out _))
            {
                thongBao = "Mật khẩu hiện tại không chính xác.";
                return false;
            }

            snapshot = tk;
            return true;
        }

        public bool DatLaiMatKhauBangOTPKhoiPhuc(
            Guid maYeuCau,
            int maTaiKhoan,
            string vaiTro,
            int maHoSo,
            string emailNhan,
            long phienBanPhien,
            string matKhauMoi,
            string xacNhanMatKhau,
            out string thongBao)
        {
            thongBao = "";

            emailNhan = (emailNhan ?? "").Trim();

            if (maYeuCau == Guid.Empty ||
                maTaiKhoan <= 0 ||
                !LaVaiTroKhoiPhucCongKhai(vaiTro) ||
                maHoSo <= 0 ||
                phienBanPhien < 0 ||
                string.IsNullOrWhiteSpace(emailNhan))
            {
                thongBao = "Phiên đặt lại mật khẩu không hợp lệ. Vui lòng thực hiện lại.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi) ||
                string.IsNullOrWhiteSpace(xacNhanMatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ mật khẩu mới và xác nhận.";
                return false;
            }

            if (matKhauMoi.Length < 8 || matKhauMoi.Length > 128)
            {
                thongBao = "Mật khẩu mới phải từ 8 đến 128 ký tự.";
                return false;
            }

            if (!string.Equals(
                matKhauMoi,
                xacNhanMatKhau,
                StringComparison.Ordinal))
            {
                thongBao = "Xác nhận mật khẩu không trùng khớp.";
                return false;
            }

            TaoThongTinMatKhau(
                matKhauMoi,
                out string matKhauHash,
                out string salt);

            bool ketQua = taiKhoanDAL.DatLaiMatKhauBangOTPKhoiPhuc(
                maYeuCau,
                maTaiKhoan,
                vaiTro,
                maHoSo,
                emailNhan,
                phienBanPhien,
                matKhauHash,
                salt,
                out string maLoi);

            if (!ketQua)
            {
                Trace.TraceWarning(
                    "LEOCare ResetPassword: DatLaiMatKhauBangOTPKhoiPhuc=false; MaLoi={0}",
                    maLoi);

                thongBao = "Không thể đặt lại mật khẩu. Phiên đặt lại có thể đã hết hạn " +
                    "hoặc đã được sử dụng. Vui lòng thực hiện lại quy trình.";
                return false;
            }

            thongBao = "Đặt lại mật khẩu thành công.";
            return true;
        }

        private static bool LaVaiTroKhoiPhucCongKhai(string vaiTro)
        {
            return vaiTro == "BenhNhan" || vaiTro == "BacSi";
        }

        // Chỉ dùng nội bộ cho luồng đổi email bệnh nhân.
        // Không đọc lại snapshot và không tự retry.


    }
}

