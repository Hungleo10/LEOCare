using QLPhongKham.DAL;
using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QLPhongKham.BLL
{
    public class LienHeBLL
    {
        private readonly LienHeDAL lienHeDAL = new LienHeDAL();

        private const int SoLanGuiTheoPhienToiDa = 5;
        private const int SoLanGuiTheoIpToiDa = 20;
        private const int SoBoDemLienHeToiDa = 5000;
        private static readonly TimeSpan CuaSoGuiTheoPhien = TimeSpan.FromMinutes(15);
        private static readonly TimeSpan CuaSoGuiTheoIp = TimeSpan.FromHours(1);
        private static readonly object KhoaBoDemLienHe = new object();
        private static readonly Dictionary<string, BoDemLienHe> CacBoDemLienHe =
            new Dictionary<string, BoDemLienHe>(StringComparer.Ordinal);
        private static DateTime LanDonDepBoDemLienHe = DateTime.MinValue;

        private sealed class BoDemLienHe
        {
            internal int SoLan;
            internal DateTime HetHan;
        }

        public bool Them(LienHeDTO lienHe)
        {
            return Them(lienHe, null, null);
        }

        public bool Them(LienHeDTO lienHe, string diaChiIP, string khoaPhien)
        {
            // 1. Kiểm tra đối tượng
            if (lienHe == null)
            {
                throw new ArgumentException(
                    "Thông tin liên hệ không hợp lệ.");
            }

            // 2. Chuẩn hóa dữ liệu
            lienHe.HoTen = (lienHe.HoTen ?? "").Trim();
            lienHe.Email = (lienHe.Email ?? "").Trim();
            lienHe.SoDienThoai = (lienHe.SoDienThoai ?? "").Trim();
            lienHe.ChuDe = (lienHe.ChuDe ?? "").Trim();
            lienHe.NoiDung = (lienHe.NoiDung ?? "").Trim();

            // 3. Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(lienHe.HoTen))
            {
                throw new ArgumentException(
                    "Vui lòng nhập họ và tên.");
            }

            if (lienHe.HoTen.Length > 100)
            {
                throw new ArgumentException(
                    "Họ tên không được vượt quá 100 ký tự.");
            }

            // 4. Kiểm tra email
            if (string.IsNullOrWhiteSpace(lienHe.Email))
            {
                throw new ArgumentException(
                    "Vui lòng nhập địa chỉ email.");
            }

            if (lienHe.Email.Length > 150)
            {
                throw new ArgumentException(
                    "Email không được vượt quá 150 ký tự.");
            }

            try
            {
                MailAddress diaChiEmail =
                    new MailAddress(lienHe.Email);

                if (!string.Equals(
                    diaChiEmail.Address,
                    lienHe.Email,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new FormatException();
                }
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Địa chỉ email không đúng định dạng.");
            }

            // 5. Kiểm tra số điện thoại (không bắt buộc)
            if (!string.IsNullOrWhiteSpace(lienHe.SoDienThoai))
            {
                if (!Regex.IsMatch(
                    lienHe.SoDienThoai,
                    @"^0[0-9]{9,10}$"))
                {
                    throw new ArgumentException(
                        "Số điện thoại phải bắt đầu bằng 0 " +
                        "và có 10 đến 11 chữ số.");
                }
            }

            // 6. Kiểm tra chủ đề
            if (string.IsNullOrWhiteSpace(lienHe.ChuDe))
            {
                throw new ArgumentException(
                    "Vui lòng nhập chủ đề liên hệ.");
            }

            if (lienHe.ChuDe.Length > 200)
            {
                throw new ArgumentException(
                    "Chủ đề không được vượt quá 200 ký tự.");
            }

            // 7. Kiểm tra nội dung
            if (string.IsNullOrWhiteSpace(lienHe.NoiDung))
            {
                throw new ArgumentException(
                    "Vui lòng nhập nội dung liên hệ.");
            }

            if (lienHe.NoiDung.Length > 2000)
            {
                throw new ArgumentException(
                    "Nội dung không được vượt quá 2000 ký tự.");
            }

            // 8. Giới hạn tần suất gửi theo IP và phiên
            if (!ChoPhepGuiLienHe(diaChiIP, khoaPhien))
            {
                throw new ArgumentException(
                    "Bạn đã gửi quá nhiều lời nhắn. Vui lòng thử lại sau.");
            }

            // 9. Dữ liệu hợp lệ -> Gọi DAL lưu vào SQL
            return lienHeDAL.Them(lienHe);
        }

        private static bool ChoPhepGuiLienHe(string diaChiIP, string khoaPhien)
        {
            DateTime now = DateTime.UtcNow;
            string ip = ChuanHoaKhoaLienHe(diaChiIP, 64);
            string phien = ChuanHoaKhoaLienHe(khoaPhien, 64);

            if (string.IsNullOrEmpty(ip))
                ip = "khong-ro";

            if (string.IsNullOrEmpty(phien))
                phien = "khong-ro";

            lock (KhoaBoDemLienHe)
            {
                DonDepBoDemLienHe(now);

                if (!TangBoDemLienHe(
                    "ip:" + ip, now, CuaSoGuiTheoIp, SoLanGuiTheoIpToiDa))
                {
                    return false;
                }

                return TangBoDemLienHe(
                    "session:" + phien, now, CuaSoGuiTheoPhien,
                    SoLanGuiTheoPhienToiDa);
            }
        }

        private static string ChuanHoaKhoaLienHe(string giaTri, int doDaiToiDa)
        {
            string chuan = (giaTri ?? "").Trim().ToLowerInvariant();
            return chuan.Length <= doDaiToiDa
                ? chuan
                : chuan.Substring(0, doDaiToiDa);
        }

        private static bool TangBoDemLienHe(
            string khoa, DateTime now, TimeSpan cuaSo, int gioiHan)
        {
            if (CacBoDemLienHe.TryGetValue(khoa, out BoDemLienHe bo) &&
                bo.HetHan > now)
            {
                if (bo.SoLan >= gioiHan)
                    return false;

                bo.SoLan++;
                return true;
            }

            if (bo != null)
                CacBoDemLienHe.Remove(khoa);

            if (CacBoDemLienHe.Count >= SoBoDemLienHeToiDa)
            {
                XoaBoDemLienHeHetHan(now);

                if (CacBoDemLienHe.Count >= SoBoDemLienHeToiDa)
                    GiamKichThuocBoDemLienHe();
            }

            CacBoDemLienHe[khoa] = new BoDemLienHe
            {
                SoLan = 1,
                HetHan = now.Add(cuaSo)
            };

            return true;
        }

        private static void DonDepBoDemLienHe(DateTime now)
        {
            if (now < LanDonDepBoDemLienHe)
                return;

            LanDonDepBoDemLienHe = now.AddMinutes(1);
            XoaBoDemLienHeHetHan(now);
        }

        private static void XoaBoDemLienHeHetHan(DateTime now)
        {
            var canXoa = new List<string>();

            foreach (var cap in CacBoDemLienHe)
            {
                if (cap.Value.HetHan <= now)
                    canXoa.Add(cap.Key);
            }

            foreach (string khoa in canXoa)
                CacBoDemLienHe.Remove(khoa);
        }

        private static void GiamKichThuocBoDemLienHe()
        {
            var danhSach = new List<KeyValuePair<string, BoDemLienHe>>(
                CacBoDemLienHe);
            danhSach.Sort((a, b) => a.Value.HetHan.CompareTo(b.Value.HetHan));

            int soCanXoa = Math.Max(1, danhSach.Count / 10);

            for (int i = 0; i < soCanXoa && i < danhSach.Count; i++)
                CacBoDemLienHe.Remove(danhSach[i].Key);
        }

        public List<LienHeDTO> LayDanhSach()
        {
            return lienHeDAL.LayDanhSach();
        }

        public LienHeDTO LayTheoMa(int maLienHe)
        {
            if (maLienHe <= 0)
            {
                return null;
            }

            return lienHeDAL.LayTheoMa(maLienHe);
        }


        public bool CapNhatTrangThai(int maLienHe, bool trangThai)
        {
            // 1. Kiểm tra mã liên hệ
            if (maLienHe <= 0)
            {
                throw new ArgumentException(
                    "Mã liên hệ không hợp lệ.");
            }

            // 2. Gọi DAL cập nhật trạng thái
            return lienHeDAL.CapNhatTrangThai(maLienHe, trangThai);
        }


    }
}
