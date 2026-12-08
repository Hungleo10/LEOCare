using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace QLPhongKham.DAL
{
    public sealed class TuChoiQuyenHoSoAdmin : UnauthorizedAccessException
    {
    }

    public sealed class LoiNghiepVuHoSoAdmin : InvalidOperationException
    {
        public LoiNghiepVuHoSoAdmin(string thongBao) : base(thongBao) { }
    }

    public class BacSiDAL
    {
        public List<BacSiDTO> LayDanhSach()
        {
            List<BacSiDTO> danhSach = new List<BacSiDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        bs.MaBacSi,
                        bs.MaTaiKhoan,
                        bs.HoTen,
                        bs.NgaySinh,
                        bs.GioiTinh,
                        bs.SoDienThoai,
                        bs.Email,
                        bs.EmailDaXacMinh,
                        bs.EmailXacMinhLuc,
                        bs.AnhDaiDien,
                        bs.MaChuyenKhoa,
                        bs.HocVi,
                        bs.SoNamKinhNghiem,
                        bs.GioiThieu,
                        bs.QuaTrinhCongTac
                    FROM BacSi bs
                    LEFT JOIN TaiKhoan tk
                        ON bs.MaTaiKhoan = tk.MaTaiKhoan
                    INNER JOIN ChuyenKhoa ck
                        ON bs.MaChuyenKhoa = ck.MaChuyenKhoa
                    ORDER BY bs.MaBacSi;
                ";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BacSiDTO bs = new BacSiDTO();

                        bs.MaBacSi = Convert.ToInt32(reader["MaBacSi"]);

                        if (reader["MaTaiKhoan"] != DBNull.Value)
                        {
                            bs.MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]);
                        }

                        bs.HoTen = reader["HoTen"].ToString();

                        if (reader["NgaySinh"] != DBNull.Value)
                        {
                            bs.NgaySinh = Convert.ToDateTime(reader["NgaySinh"]);
                        }

                        bs.GioiTinh =
                            reader["GioiTinh"] == DBNull.Value
                                ? ""
                                : reader["GioiTinh"].ToString();

                        bs.SoDienThoai =
                            reader["SoDienThoai"] == DBNull.Value
                                ? ""
                                : reader["SoDienThoai"].ToString();

                        bs.Email =
                            reader["Email"] == DBNull.Value
                                ? ""
                                : reader["Email"].ToString();

                        bs.EmailDaXacMinh =
                            reader["EmailDaXacMinh"] == DBNull.Value
                                ? null
                                : reader["EmailDaXacMinh"].ToString();

                        bs.EmailXacMinhLuc =
                            reader["EmailXacMinhLuc"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["EmailXacMinhLuc"]);

                        bs.AnhDaiDien =
                            reader["AnhDaiDien"] == DBNull.Value
                                ? ""
                                : reader["AnhDaiDien"].ToString();

                        bs.MaChuyenKhoa =
                            Convert.ToInt32(reader["MaChuyenKhoa"]);

                        // Thông tin chuyên môn
                        bs.HocVi = reader["HocVi"] == DBNull.Value
                            ? ""
                            : reader["HocVi"].ToString();

                        bs.SoNamKinhNghiem = reader["SoNamKinhNghiem"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["SoNamKinhNghiem"]);

                        bs.GioiThieu = reader["GioiThieu"] == DBNull.Value
                            ? ""
                            : reader["GioiThieu"].ToString();

                        bs.QuaTrinhCongTac = reader["QuaTrinhCongTac"] == DBNull.Value
                            ? ""
                            : reader["QuaTrinhCongTac"].ToString();

                        danhSach.Add(bs);
                    }
                }
            }
            return danhSach;
        }

        private const string DieuKienNhanLich = @"
            EXISTS (SELECT 1 FROM TaiKhoan tk
                    WHERE tk.MaTaiKhoan = BacSi.MaTaiKhoan
                      AND CONVERT(varbinary(max), CONVERT(nvarchar(max), tk.VaiTro)) =
                          CONVERT(varbinary(max), N'BacSi')
                      AND tk.TrangThai = 1 AND tk.DaXoa = 0)
            AND NOT EXISTS (SELECT 1 FROM BacSi bs
                            WHERE bs.MaTaiKhoan = BacSi.MaTaiKhoan AND bs.MaBacSi <> BacSi.MaBacSi)
            AND NOT EXISTS (SELECT 1 FROM BenhNhan bn WHERE bn.MaTaiKhoan = BacSi.MaTaiKhoan)";

        public async Task<Tuple<List<ChuyenKhoaDTO>, List<BacSiDTO>>> DocDanhBaCongKhaiAsync(CancellationToken token)
        {
            const string sql = @"
                SELECT MaChuyenKhoa, TenChuyenKhoa FROM ChuyenKhoa ORDER BY MaChuyenKhoa;
                SELECT MaBacSi, HoTen, MaChuyenKhoa, HocVi, SoNamKinhNghiem, GioiThieu, QuaTrinhCongTac
                FROM BacSi ORDER BY MaBacSi;";
            var chuyenKhoa = new List<ChuyenKhoaDTO>();
            var bacSi = new List<BacSiDTO>();
            using (var conn = KetNoi.TaoKetNoi())
            using (var cmd = new SqlCommand(sql, conn))
            {
                await conn.OpenAsync(token).ConfigureAwait(false);
                using (var reader = await cmd.ExecuteReaderAsync(token).ConfigureAwait(false))
                {
                    while (await reader.ReadAsync(token).ConfigureAwait(false))
                        chuyenKhoa.Add(new ChuyenKhoaDTO
                        {
                            MaChuyenKhoa = reader.GetInt32(0),
                            TenChuyenKhoa = reader[1].ToString()
                        });

                    if (await reader.NextResultAsync(token).ConfigureAwait(false))
                    {
                        while (await reader.ReadAsync(token).ConfigureAwait(false))
                            bacSi.Add(new BacSiDTO
                            {
                                MaBacSi = reader.GetInt32(0),
                                HoTen = reader[1].ToString(),
                                MaChuyenKhoa = reader.GetInt32(2),
                                HocVi = reader[3].ToString(),
                                SoNamKinhNghiem = reader.IsDBNull(4) ? (int?)null : Convert.ToInt32(reader[4]),
                                GioiThieu = reader[5].ToString(),
                                QuaTrinhCongTac = reader[6].ToString()
                            });
                    }
                }
            }
            return Tuple.Create(chuyenKhoa, bacSi);
        }

        internal static void KiemTraBacSiNhanLich(SqlConnection conn, SqlTransaction tran, int maBacSi)
        {
            // Người gọi đang ở giao dịch Serializable: giữ trạng thái và liên kết đến khi ghi lịch.
            string sql = "SELECT 1 FROM BacSi WHERE MaBacSi = @MaBacSi AND " + DieuKienNhanLich;
            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                if (cmd.ExecuteScalar() == null)
                    throw new LoiNghiepVuHoSoAdmin("Bác sĩ hiện không thể nhận lịch. Vui lòng chọn bác sĩ khác.");
            }
        }

        public List<BacSiDTO> LayTheoChuyenKhoa(int maChuyenKhoa, bool chiNhanLich = false)
        {
            List<BacSiDTO> danhSach = new List<BacSiDTO>();

            string sql = @"
                    SELECT
                MaBacSi,
                HoTen,
                MaChuyenKhoa,
                AnhDaiDien,
                HocVi,
                SoNamKinhNghiem,
                GioiThieu,
                QuaTrinhCongTac
            FROM BacSi
             WHERE (@MaChuyenKhoa = 0 OR MaChuyenKhoa = @MaChuyenKhoa)" +
                (chiNhanLich ? " AND " + DieuKienNhanLich : "") + " ORDER BY HoTen;";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaChuyenKhoa", SqlDbType.Int)
                    .Value = maChuyenKhoa;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BacSiDTO bs = new BacSiDTO();

                        bs.MaBacSi =
                            Convert.ToInt32(reader["MaBacSi"]);

                        bs.HoTen =
                            reader["HoTen"].ToString();

                        bs.MaChuyenKhoa =
                            Convert.ToInt32(reader["MaChuyenKhoa"]);

                        // Lấy đường dẫn ảnh từ SQL Server
                        bs.AnhDaiDien = reader["AnhDaiDien"] == DBNull.Value
                            ? ""
                            : reader["AnhDaiDien"].ToString();

                        // Thông tin chuyên môn
                        bs.HocVi = reader["HocVi"] == DBNull.Value
                            ? ""
                            : reader["HocVi"].ToString();

                        bs.SoNamKinhNghiem = reader["SoNamKinhNghiem"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["SoNamKinhNghiem"]);

                        bs.GioiThieu = reader["GioiThieu"] == DBNull.Value
                            ? ""
                            : reader["GioiThieu"].ToString();

                        bs.QuaTrinhCongTac = reader["QuaTrinhCongTac"] == DBNull.Value
                            ? ""
                            : reader["QuaTrinhCongTac"].ToString();

                        danhSach.Add(bs);
                    }
                }
            }

            return danhSach;
        }



        public bool Them(BacSiDTO bs)
        {
            return Them(bs, null, out _);
        }

        public bool ThemBacSiChoAdmin(int maAdmin, BacSiDTO bs, out bool daBatDauCommit)
        {
            return Them(bs, maAdmin, out daBatDauCommit);
        }

        private bool Them(BacSiDTO bs, int? maAdmin, out bool daBatDauCommit)
        {
            return GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                if (maAdmin.HasValue && bs.MaTaiKhoan.HasValue)
                    KiemTraTaiKhoanGanBacSi(conn, tran, bs.MaTaiKhoan.Value, null);

                string sql = @"
            INSERT INTO BacSi
            (
                MaTaiKhoan, HoTen, NgaySinh,
                GioiTinh, SoDienThoai, Email,
                AnhDaiDien, MaChuyenKhoa,
                HocVi, SoNamKinhNghiem,
                GioiThieu, QuaTrinhCongTac
            )
            VALUES
            (
                @MaTaiKhoan, @HoTen, @NgaySinh,
                @GioiTinh, @SoDienThoai, @Email,
                @AnhDaiDien, @MaChuyenKhoa,
                @HocVi, @SoNamKinhNghiem,
                @GioiThieu, @QuaTrinhCongTac
            )";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaTaiKhoan",
                        bs.MaTaiKhoan.HasValue
                            ? (object)bs.MaTaiKhoan.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@HoTen", bs.HoTen);

                    cmd.Parameters.AddWithValue("@NgaySinh",
                        bs.NgaySinh.HasValue
                            ? (object)bs.NgaySinh.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@GioiTinh",
                        string.IsNullOrWhiteSpace(bs.GioiTinh)
                            ? (object)DBNull.Value
                            : bs.GioiTinh);

                    cmd.Parameters.AddWithValue("@SoDienThoai",
                        string.IsNullOrWhiteSpace(bs.SoDienThoai)
                            ? (object)DBNull.Value
                            : bs.SoDienThoai);

                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrWhiteSpace(bs.Email)
                            ? (object)DBNull.Value
                            : bs.Email);

                    cmd.Parameters.AddWithValue("@AnhDaiDien",
                        string.IsNullOrWhiteSpace(bs.AnhDaiDien)
                            ? (object)DBNull.Value
                            : bs.AnhDaiDien);

                    cmd.Parameters.AddWithValue(
                        "@MaChuyenKhoa", bs.MaChuyenKhoa);

                    // Bốn trường hồ sơ chuyên môn mới
                    cmd.Parameters.Add("@HocVi", SqlDbType.NVarChar, 100)
                        .Value = string.IsNullOrWhiteSpace(bs.HocVi)
                            ? (object)DBNull.Value : bs.HocVi;

                    cmd.Parameters.Add("@SoNamKinhNghiem", SqlDbType.Int)
                        .Value = bs.SoNamKinhNghiem.HasValue
                            ? (object)bs.SoNamKinhNghiem.Value
                            : DBNull.Value;

                    cmd.Parameters.Add("@GioiThieu", SqlDbType.NVarChar, -1)
                        .Value = string.IsNullOrWhiteSpace(bs.GioiThieu)
                            ? (object)DBNull.Value : bs.GioiThieu;

                    cmd.Parameters.Add("@QuaTrinhCongTac", SqlDbType.NVarChar, -1)
                        .Value = string.IsNullOrWhiteSpace(bs.QuaTrinhCongTac)
                            ? (object)DBNull.Value : bs.QuaTrinhCongTac;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }, out daBatDauCommit);
        }

        public BacSiDTO LayTheoMaTaiKhoan(int maTaiKhoan)
        {
            bool trungLienKet;
            return LayTheoMaTaiKhoan(maTaiKhoan, false, out trungLienKet);
        }

        public BacSiDTO TraCuuHoSoBaoMat(int maTaiKhoan, out bool trungLienKet)
        {
            return LayTheoMaTaiKhoan(maTaiKhoan, true, out trungLienKet);
        }

        private BacSiDTO LayTheoMaTaiKhoan(
            int maTaiKhoan, bool kiemTraTrung, out bool trungLienKet)
        {
            trungLienKet = false;
            if (maTaiKhoan <= 0)
                return null;

            string cotVaNguon = @"
            bs.MaBacSi,
            bs.MaTaiKhoan,
            bs.HoTen,
            bs.NgaySinh,
            bs.GioiTinh,
            bs.SoDienThoai,
            bs.Email,
            bs.EmailDaXacMinh,
            bs.EmailXacMinhLuc,
            bs.AnhDaiDien,
            bs.MaChuyenKhoa,
            bs.HocVi,
            bs.SoNamKinhNghiem,
            bs.GioiThieu,
            bs.QuaTrinhCongTac
        FROM BacSi bs
        INNER JOIN TaiKhoan tk
            ON bs.MaTaiKhoan = tk.MaTaiKhoan
        WHERE bs.MaTaiKhoan = @MaTaiKhoan
            AND tk.VaiTro = N'BacSi'";

            // Kiểm tra số bản ghi trước khi đọc dữ liệu của một hồ sơ cụ thể.
            string sql = kiemTraTrung
                ? "SELECT HoSo.*, COUNT(*) OVER () AS SoLienKet FROM (SELECT TOP (2)" + cotVaNguon + ") AS HoSo"
                : "SELECT" + cotVaNguon;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(
                    "@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        if (kiemTraTrung && reader.GetInt32(reader.GetOrdinal("SoLienKet")) > 1)
                        {
                            trungLienKet = true;
                            return null;
                        }

                        BacSiDTO bs = new BacSiDTO();

                        bs.MaBacSi =
                            Convert.ToInt32(reader["MaBacSi"]);

                        bs.MaTaiKhoan =
                            Convert.ToInt32(reader["MaTaiKhoan"]);

                        bs.HoTen =
                            reader["HoTen"].ToString();

                        bs.NgaySinh =
                            reader["NgaySinh"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["NgaySinh"]);

                        bs.GioiTinh =
                            reader["GioiTinh"] == DBNull.Value
                            ? ""
                            : reader["GioiTinh"].ToString();

                        bs.SoDienThoai =
                            reader["SoDienThoai"] == DBNull.Value
                            ? ""
                            : reader["SoDienThoai"].ToString();

                        bs.Email =
                            reader["Email"] == DBNull.Value
                            ? ""
                            : reader["Email"].ToString();

                        bs.EmailDaXacMinh =
                            reader["EmailDaXacMinh"] == DBNull.Value
                            ? null
                            : reader["EmailDaXacMinh"].ToString();

                        bs.EmailXacMinhLuc =
                            reader["EmailXacMinhLuc"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["EmailXacMinhLuc"]);

                        bs.AnhDaiDien =
                            reader["AnhDaiDien"] == DBNull.Value
                            ? ""
                            : reader["AnhDaiDien"].ToString();

                        bs.MaChuyenKhoa =
                            Convert.ToInt32(reader["MaChuyenKhoa"]);

                        bs.HocVi =
                            reader["HocVi"] == DBNull.Value
                            ? ""
                            : reader["HocVi"].ToString();

                        bs.SoNamKinhNghiem =
                            reader["SoNamKinhNghiem"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(
                                reader["SoNamKinhNghiem"]);

                        bs.GioiThieu =
                            reader["GioiThieu"] == DBNull.Value
                            ? ""
                            : reader["GioiThieu"].ToString();

                        bs.QuaTrinhCongTac =
                            reader["QuaTrinhCongTac"] == DBNull.Value
                                ? ""
                                : reader["QuaTrinhCongTac"].ToString();

                        return bs;
                    }
                }
            }

            return null;
        }
        public bool CapNhatHoSoCaNhan(
    int maTaiKhoan, BacSiDTO bs)
        {
            return CapNhatHoSoCaNhan(maTaiKhoan, null, bs);
        }

        public bool CapNhatHoSoCaNhan(int maTaiKhoan, int? maBacSiDaXacMinh, BacSiDTO bs)
        {
            if (maTaiKhoan <= 0 || bs == null)
            {
                return false;
            }

            string sql = @"
                UPDATE BacSi
                SET
                    SoDienThoai = @SoDienThoai,
                    GioiThieu = @GioiThieu
                WHERE MaBacSi = @MaHoSo AND MaTaiKhoan = @MaTaiKhoan";

            return GhiHoSoCaNhan(maTaiKhoan, maBacSiDaXacMinh, "BacSi", sql, cmd =>
            {
                cmd.Parameters.Add(
                    "@SoDienThoai", SqlDbType.NVarChar, -1)
                    .Value = string.IsNullOrWhiteSpace(bs.SoDienThoai)
                        ? (object)DBNull.Value
                        : bs.SoDienThoai.Trim();

                cmd.Parameters.Add(
                    "@GioiThieu", SqlDbType.NVarChar, -1)
                    .Value = string.IsNullOrWhiteSpace(bs.GioiThieu)
                        ? (object)DBNull.Value
                        : bs.GioiThieu.Trim();

            }, out _);
        }


        public bool CapNhat(BacSiDTO bs)
        {
            return CapNhat(bs, null, true, null, out _);
        }

        public bool CapNhatBacSiChoAdmin(int maAdmin, BacSiDTO bs, int? maTaiKhoanLucChon,
            out bool daBatDauCommit)
        {
            return CapNhat(bs, maAdmin, bs.MaTaiKhoan != maTaiKhoanLucChon,
                maTaiKhoanLucChon, out daBatDauCommit);
        }

        private bool CapNhat(BacSiDTO bs, int? maAdmin, bool doiLienKet, int? maTaiKhoanLucChon,
            out bool daBatDauCommit)
        {
            return GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                if (maAdmin.HasValue && doiLienKet)
                {
                    const string sqlLienKet = @"
                        SELECT MaTaiKhoan FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaBacSi = @MaBacSi";
                    using (var cmd = new SqlCommand(sqlLienKet, conn, tran))
                    {
                        cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bs.MaBacSi;
                        object maHienTai = cmd.ExecuteScalar();
                        if (maHienTai == null)
                            return false;
                        int? lienKetHienTai = maHienTai == DBNull.Value ? (int?)null : Convert.ToInt32(maHienTai);
                        if (lienKetHienTai != maTaiKhoanLucChon)
                            throw new LoiNghiepVuHoSoAdmin("Liên kết đã thay đổi. Vui lòng chọn lại hồ sơ.");
                    }

                    if (bs.MaTaiKhoan.HasValue)
                        KiemTraTaiKhoanGanBacSi(conn, tran, bs.MaTaiKhoan.Value, bs.MaBacSi);
                }

                string emailCu = null;
                int? maTaiKhoanLienKet = null;

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT Email, MaTaiKhoan
                    FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaBacSi = @MaBacSi;", conn, tran))
                {
                    cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = bs.MaBacSi;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        emailCu = reader.IsDBNull(0) ? null : reader.GetString(0);
                        maTaiKhoanLienKet = reader.IsDBNull(1)
                            ? (int?)null
                            : reader.GetInt32(1);
                    }
                }

                bool ghiAnh = !maAdmin.HasValue || !string.IsNullOrWhiteSpace(bs.AnhDaiDien);
                string sql = @"
            UPDATE BacSi
            SET
                HoTen = @HoTen,
                NgaySinh = @NgaySinh,
                GioiTinh = @GioiTinh,
                SoDienThoai = @SoDienThoai,
                Email = @Email,
                EmailDaXacMinh = CASE
                    WHEN ISNULL(Email, N'') <> ISNULL(@Email, N'')
                    THEN NULL
                    ELSE EmailDaXacMinh
                END,
                EmailXacMinhLuc = CASE
                    WHEN ISNULL(Email, N'') <> ISNULL(@Email, N'')
                    THEN NULL
                    ELSE EmailXacMinhLuc
                END,
                MaChuyenKhoa = @MaChuyenKhoa,
                HocVi = @HocVi,
                SoNamKinhNghiem = @SoNamKinhNghiem,
                GioiThieu = @GioiThieu,
                QuaTrinhCongTac = @QuaTrinhCongTac";
                if (doiLienKet)
                    sql += ", MaTaiKhoan = @MaTaiKhoan";
                if (ghiAnh)
                    sql += ", AnhDaiDien = @AnhDaiDien";
                sql += " WHERE MaBacSi = @MaBacSi";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@MaBacSi", bs.MaBacSi);

                    if (doiLienKet)
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value =
                            (object)bs.MaTaiKhoan ?? DBNull.Value;

                    cmd.Parameters.AddWithValue("@HoTen", bs.HoTen);

                    cmd.Parameters.AddWithValue("@NgaySinh",
                        bs.NgaySinh.HasValue
                            ? (object)bs.NgaySinh.Value
                            : DBNull.Value);

                    cmd.Parameters.AddWithValue("@GioiTinh",
                        string.IsNullOrWhiteSpace(bs.GioiTinh)
                            ? (object)DBNull.Value
                            : bs.GioiTinh);

                    cmd.Parameters.AddWithValue("@SoDienThoai",
                        string.IsNullOrWhiteSpace(bs.SoDienThoai)
                            ? (object)DBNull.Value
                            : bs.SoDienThoai);

                    cmd.Parameters.AddWithValue("@Email",
                        string.IsNullOrWhiteSpace(bs.Email)
                            ? (object)DBNull.Value
                            : bs.Email);

                    if (ghiAnh)
                        cmd.Parameters.AddWithValue("@AnhDaiDien",
                            string.IsNullOrWhiteSpace(bs.AnhDaiDien)
                                ? (object)DBNull.Value
                                : bs.AnhDaiDien);

                    cmd.Parameters.AddWithValue(
                        "@MaChuyenKhoa", bs.MaChuyenKhoa);

                    // Bốn trường hồ sơ chuyên môn mới
                    cmd.Parameters.Add("@HocVi", SqlDbType.NVarChar, 100)
                        .Value = string.IsNullOrWhiteSpace(bs.HocVi)
                            ? (object)DBNull.Value : bs.HocVi;

                    cmd.Parameters.Add("@SoNamKinhNghiem", SqlDbType.Int)
                        .Value = bs.SoNamKinhNghiem.HasValue
                            ? (object)bs.SoNamKinhNghiem.Value
                            : DBNull.Value;

                    cmd.Parameters.Add("@GioiThieu", SqlDbType.NVarChar, -1)
                        .Value = string.IsNullOrWhiteSpace(bs.GioiThieu)
                            ? (object)DBNull.Value : bs.GioiThieu;

                    cmd.Parameters.Add("@QuaTrinhCongTac", SqlDbType.NVarChar, -1)
                        .Value = string.IsNullOrWhiteSpace(bs.QuaTrinhCongTac)
                            ? (object)DBNull.Value : bs.QuaTrinhCongTac;

                    if (cmd.ExecuteNonQuery() <= 0)
                        return false;
                }

                bool doiEmail = !string.Equals(
                    emailCu ?? "",
                    bs.Email ?? "",
                    StringComparison.OrdinalIgnoreCase);

                bool doiTaiKhoan = doiLienKet &&
                    maTaiKhoanLienKet != bs.MaTaiKhoan;

                if (doiTaiKhoan)
                {
                    // Liên kết thực sự đổi: vô hiệu hóa phiên cũ của cả hai tài khoản.
                    TangPhienBanPhienTaiKhoan(conn, tran, maTaiKhoanLienKet);
                    TangPhienBanPhienTaiKhoan(conn, tran, bs.MaTaiKhoan);

                    using (SqlCommand cmd = new SqlCommand(@"
                        UPDATE BacSi
                        SET EmailDaXacMinh = NULL,
                            EmailXacMinhLuc = NULL
                        WHERE MaBacSi = @MaBacSi;", conn, tran))
                    {
                        cmd.Parameters.Add("@MaBacSi", SqlDbType.Int)
                            .Value = bs.MaBacSi;
                        cmd.ExecuteNonQuery();
                    }
                }

                if (doiEmail || doiTaiKhoan)
                {
                    if (maTaiKhoanLienKet.HasValue)
                    {
                        if (tran != null)
                        {
                            OTPDAL.HuyOTPTheoTaiKhoan(
                                conn, tran, maTaiKhoanLienKet.Value, null);
                        }
                        else
                        {
                            new OTPDAL().HuyOTPTheoTaiKhoan(
                                maTaiKhoanLienKet.Value, null);
                        }
                    }

                    if (doiTaiKhoan && bs.MaTaiKhoan.HasValue)
                    {
                        if (tran != null)
                        {
                            OTPDAL.HuyOTPTheoTaiKhoan(
                                conn, tran, bs.MaTaiKhoan.Value, null);
                        }
                        else
                        {
                            new OTPDAL().HuyOTPTheoTaiKhoan(
                                bs.MaTaiKhoan.Value, null);
                        }
                    }
                }

                return true;
            }, out daBatDauCommit);
        }

        // Gọi trong cùng transaction ghi hồ sơ. Chỉ dùng khi liên kết thực sự đổi.
        private static void TangPhienBanPhienTaiKhoan(
            SqlConnection conn, SqlTransaction tran, int? maTaiKhoan)
        {
            if (!maTaiKhoan.HasValue || maTaiKhoan.Value <= 0)
                return;

            using (SqlCommand cmd = new SqlCommand(@"
                UPDATE TaiKhoan
                SET PhienBanPhien = PhienBanPhien + 1
                WHERE MaTaiKhoan = @MaTaiKhoan
                  AND DaXoa = 0;", conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan.Value;
                cmd.ExecuteNonQuery();
            }
        }

        public bool CapNhatAnhDaiDien(
    int maTaiKhoan, string anhDaiDien)
        {
            return CapNhatAnhDaiDien(maTaiKhoan, null, anhDaiDien, out _);
        }

        public bool CapNhatAnhDaiDien(
            int maTaiKhoan, int? maBacSiDaXacMinh, string anhDaiDien, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (maTaiKhoan <= 0 ||
                string.IsNullOrWhiteSpace(anhDaiDien))
            {
                return false;
            }

            string sql = @"
                UPDATE BacSi
                SET AnhDaiDien = @AnhDaiDien
                WHERE MaBacSi = @MaHoSo AND MaTaiKhoan = @MaTaiKhoan";

            return GhiHoSoCaNhan(maTaiKhoan, maBacSiDaXacMinh, "BacSi", sql, cmd =>
            {
                cmd.Parameters.Add(
                    "@AnhDaiDien", SqlDbType.NVarChar, -1)
                    .Value = anhDaiDien.Trim();
            }, out daBatDauCommit);
        }

        internal static bool GhiHoSoCaNhan(
            int maTaiKhoan, int? maHoSoDaXacMinh, string vaiTro, string sql,
            Action<SqlCommand> ganDuLieu, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (maTaiKhoan <= 0 || (vaiTro != "BacSi" && vaiTro != "BenhNhan"))
                throw new UnauthorizedAccessException();

            // Giữ thứ tự hồ sơ → tài khoản như 2.4b–2.4c. Lấy khóa cập nhật
            // ngay từ lúc tìm hồ sơ để hai thao tác lưu không cùng nâng khóa đọc.
            string sqlHoSo = vaiTro == "BacSi"
                ? "SELECT TOP (2) MaBacSi FROM BacSi WITH (UPDLOCK, HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan"
                : "SELECT TOP (2) MaBenhNhan FROM BenhNhan WITH (UPDLOCK, HOLDLOCK) WHERE MaTaiKhoan = @MaTaiKhoan";
            const string sqlTaiKhoan = @"
                SELECT VaiTro FROM TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 1 AND VaiTro = @VaiTro";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    int maHoSo;
                    using (SqlCommand cmd = new SqlCommand(sqlHoSo, conn, tran))
                    {
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new UnauthorizedAccessException();

                            maHoSo = reader.GetInt32(0);
                            if (maHoSo <= 0 || reader.Read() ||
                                (maHoSoDaXacMinh.HasValue && maHoSoDaXacMinh.Value != maHoSo))
                                throw new UnauthorizedAccessException();
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(sqlTaiKhoan, conn, tran))
                    {
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                        cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                        if (!string.Equals(cmd.ExecuteScalar() as string, vaiTro, StringComparison.Ordinal))
                            throw new UnauthorizedAccessException();
                    }

                    using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                    {
                        cmd.Parameters.Add("@MaHoSo", SqlDbType.Int).Value = maHoSo;
                        cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                        ganDuLieu(cmd);
                        if (cmd.ExecuteNonQuery() != 1)
                            return false;
                    }

                    // Cờ này cho luồng ảnh biết có thể SQL đã commit dù Commit() ném lỗi.
                    daBatDauCommit = true;
                    tran.Commit();
                    return true;
                }
            }
        }
        public bool Xoa(int maBacSi)
        {
            return Xoa(maBacSi, null);
        }

        public bool XoaBacSiChoAdmin(int maAdmin, int maBacSi)
        {
            return Xoa(maBacSi, maAdmin);
        }

        private bool Xoa(int maBacSi, int? maAdmin)
        {
            return GhiHoSoChoAdmin(maAdmin, (conn, tran) =>
            {
                string sql = @"
                    DELETE FROM BacSi
                    WHERE MaBacSi = @MaBacSi AND MaTaiKhoan IS NULL;
                    IF @@ROWCOUNT = 0 AND EXISTS (
                        SELECT 1 FROM BacSi WHERE MaBacSi = @MaBacSi AND MaTaiKhoan IS NOT NULL)
                        THROW 50001, N'Hồ sơ bác sĩ còn liên kết tài khoản.', 1;";

                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue(
                        "@MaBacSi", maBacSi);

                    return cmd.ExecuteNonQuery() > 0;
                }
            }, out _);
        }

        internal static bool GhiHoSoChoAdmin(int? maAdmin,
            Func<SqlConnection, SqlTransaction, bool> ghi, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            using (var conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                if (!maAdmin.HasValue)
                    return ghi(conn, null);

                using (var tran = conn.BeginTransaction())
                {
                    XacMinhTaiKhoanDangHoatDong(conn, tran, maAdmin.Value, "Admin");
                    if (!ghi(conn, tran))
                        return false;

                    daBatDauCommit = true;
                    tran.Commit();
                    return true;
                }
            }
        }

        private static void KiemTraTaiKhoanGanBacSi(SqlConnection conn, SqlTransaction tran,
            int maTaiKhoan, int? maBacSi)
        {
            // Giữ khóa phạm vi theo cùng thứ tự bảng với luồng xóa tài khoản 2.4a.
            const string sqlBacSi = @"
                SELECT TOP (1) MaBacSi FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan AND (@MaBacSi IS NULL OR MaBacSi <> @MaBacSi)";
            const string sqlBenhNhan = @"
                SELECT TOP (1) MaBenhNhan FROM BenhNhan WITH (UPDLOCK, HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan";

            using (var cmd = new SqlCommand(sqlBacSi, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = (object)maBacSi ?? DBNull.Value;
                if (cmd.ExecuteScalar() != null)
                    throw new LoiNghiepVuHoSoAdmin("Tài khoản đã liên kết với hồ sơ khác.");

                cmd.CommandText = sqlBenhNhan;
                if (cmd.ExecuteScalar() != null)
                    throw new LoiNghiepVuHoSoAdmin("Tài khoản đã liên kết với hồ sơ khác.");
            }

            XacMinhTaiKhoanDangHoatDong(conn, tran, maTaiKhoan, "BacSi");
        }

        private static void XacMinhTaiKhoanDangHoatDong(
            SqlConnection conn, SqlTransaction tran, int maTaiKhoan, string vaiTro)
        {
            const string sql = @"
                SELECT VaiTro FROM TaiKhoan WITH (HOLDLOCK)
                WHERE MaTaiKhoan = @MaTaiKhoan AND TrangThai = 1 AND VaiTro = @VaiTro";
            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int).Value = maTaiKhoan;
                cmd.Parameters.Add("@VaiTro", SqlDbType.NVarChar, 20).Value = vaiTro;
                if (maTaiKhoan > 0 && string.Equals(cmd.ExecuteScalar() as string, vaiTro, StringComparison.Ordinal))
                    return;
                if (vaiTro == "Admin")
                    throw new TuChoiQuyenHoSoAdmin();
                throw new LoiNghiepVuHoSoAdmin("Tài khoản đích phải đang hoạt động và có vai trò bác sĩ.");
            }
        }
        public bool LayTrangThaiEmail(
            int maTaiKhoan,
            out string email,
            out string emailDaXacMinh,
            out DateTime? emailXacMinhLuc)
        {
            email = null;
            emailDaXacMinh = null;
            emailXacMinhLuc = null;

            if (maTaiKhoan <= 0)
                return false;

            try
            {
                using (SqlConnection conn = KetNoi.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT TOP (2) Email, EmailDaXacMinh, EmailXacMinhLuc
                    FROM BacSi
                    WHERE MaTaiKhoan = @MaTaiKhoan;", conn))
                {
                    cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                        .Value = maTaiKhoan;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        email = reader.IsDBNull(0) ? null : reader.GetString(0);
                        emailDaXacMinh = reader.IsDBNull(1) ? null : reader.GetString(1);
                        emailXacMinhLuc = reader.IsDBNull(2)
                            ? (DateTime?)null
                            : reader.GetDateTime(2);

                        return !reader.Read();
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.TraceError("Lỗi đọc trạng thái email bác sĩ. Loại lỗi: {0}",
                    ex.GetType().Name);
                return false;
            }
        }

        public bool DoiEmailCaNhan(
            int maTaiKhoan,
            int maBacSi,
            string emailCu,
            string emailMoi,
            long phienBanPhien,
            string matKhauHashCu,
            string saltCu)
        {
            if (maTaiKhoan <= 0 ||
                maBacSi <= 0 ||
                string.IsNullOrWhiteSpace(emailMoi) ||
                string.IsNullOrWhiteSpace(matKhauHashCu) ||
                string.IsNullOrWhiteSpace(saltCu))
            {
                return false;
            }

            emailCu = (emailCu ?? "").Trim();
            emailMoi = emailMoi.Trim();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        string emailHienTai = null;

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT TOP (2) MaBacSi, Email
                            FROM BacSi WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan;", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }

                                int maBacSiDb = reader.GetInt32(0);
                                emailHienTai = reader.IsDBNull(1)
                                    ? ""
                                    : reader.GetString(1);

                                if (maBacSiDb != maBacSi || reader.Read())
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (!string.Equals(
                            emailHienTai,
                            emailCu,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT VaiTro, TrangThai, DaXoa, PhienBanPhien, MatKhau, Salt
                            FROM TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaTaiKhoan = @MaTaiKhoan
                              AND NOT EXISTS (
                                  SELECT 1 FROM BenhNhan y
                                  WHERE y.MaTaiKhoan = @MaTaiKhoan);", conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read() ||
                                    !string.Equals(reader.GetString(0), "BacSi", StringComparison.Ordinal) ||
                                    !reader.GetBoolean(1) ||
                                    reader.GetBoolean(2) ||
                                    reader.GetInt64(3) != phienBanPhien ||
                                    reader.IsDBNull(4) ||
                                    reader.IsDBNull(5) ||
                                    !string.Equals(reader.GetString(4), matKhauHashCu, StringComparison.Ordinal) ||
                                    !string.Equals(reader.GetString(5), saltCu, StringComparison.Ordinal))
                                {
                                    tran.Rollback();
                                    return false;
                                }
                            }
                        }

                        if (!TaiKhoanDAL.KhoaEmailXacMinh(
                                conn, tran, emailMoi) ||
                            TaiKhoanDAL.EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                conn, tran, emailMoi, maTaiKhoan))
                        {
                            tran.Rollback();
                            return false;
                        }

                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE BacSi
                            SET Email = @EmailMoi,
                                EmailDaXacMinh = NULL,
                                EmailXacMinhLuc = NULL
                            WHERE MaBacSi = @MaBacSi
                              AND MaTaiKhoan = @MaTaiKhoan
                              AND ISNULL(Email, N'') = @EmailCu;", conn, tran))
                        {
                            cmd.Parameters.Add("@EmailMoi", SqlDbType.NVarChar, 100)
                                .Value = emailMoi;
                            cmd.Parameters.Add("@MaBacSi", SqlDbType.Int)
                                .Value = maBacSi;
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTaiKhoan;
                            cmd.Parameters.Add("@EmailCu", SqlDbType.NVarChar, 100)
                                .Value = emailCu;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tran.Rollback();
                                return false;
                            }
                        }

                        OTPDAL.HuyOTPTheoTaiKhoan(
                            conn, tran, maTaiKhoan, null);

                        tran.Commit();
                        return true;
                    }
                    catch
                    {
                        if (tran.Connection != null)
                            tran.Rollback();
                        throw;
                    }
                }
            }
        }

        public int DemSoLuong()
        {
            string sql = "SELECT COUNT(*) FROM BacSi";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public BacSiDTO LayTheoMa(int maBacSi)
        {
            string sql = @"
                SELECT
                    MaBacSi,
                    MaTaiKhoan,
                    HoTen,
                    NgaySinh,
                    GioiTinh,
                    SoDienThoai,
                    Email,
                    EmailDaXacMinh,
                    EmailXacMinhLuc,
                    AnhDaiDien,
                    MaChuyenKhoa,
                    HocVi,
                    SoNamKinhNghiem,
                    GioiThieu,
                    QuaTrinhCongTac
                FROM BacSi
                WHERE MaBacSi = @MaBacSi";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        BacSiDTO bs = new BacSiDTO();

                        bs.MaBacSi = Convert.ToInt32(reader["MaBacSi"]);

                        bs.MaTaiKhoan = reader["MaTaiKhoan"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["MaTaiKhoan"]);

                        bs.HoTen = reader["HoTen"].ToString();

                        bs.NgaySinh = reader["NgaySinh"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["NgaySinh"]);

                        bs.GioiTinh = reader["GioiTinh"] == DBNull.Value
                            ? ""
                            : reader["GioiTinh"].ToString();

                        bs.SoDienThoai = reader["SoDienThoai"] == DBNull.Value
                            ? ""
                            : reader["SoDienThoai"].ToString();

                        bs.Email = reader["Email"] == DBNull.Value
                            ? ""
                            : reader["Email"].ToString();

                        bs.EmailDaXacMinh =
                            reader["EmailDaXacMinh"] == DBNull.Value
                                ? null
                                : reader["EmailDaXacMinh"].ToString();

                        bs.EmailXacMinhLuc =
                            reader["EmailXacMinhLuc"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["EmailXacMinhLuc"]);

                        bs.AnhDaiDien = reader["AnhDaiDien"] == DBNull.Value
                            ? ""
                            : reader["AnhDaiDien"].ToString();

                        bs.MaChuyenKhoa =
                            Convert.ToInt32(reader["MaChuyenKhoa"]);

                        bs.HocVi = reader["HocVi"] == DBNull.Value
                            ? ""
                            : reader["HocVi"].ToString();

                        bs.SoNamKinhNghiem =
                            reader["SoNamKinhNghiem"] == DBNull.Value
                            ? (int?)null
                            : Convert.ToInt32(reader["SoNamKinhNghiem"]);

                        bs.GioiThieu = reader["GioiThieu"] == DBNull.Value
                            ? ""
                            : reader["GioiThieu"].ToString();

                        bs.QuaTrinhCongTac =
                            reader["QuaTrinhCongTac"] == DBNull.Value
                            ? ""
                            : reader["QuaTrinhCongTac"].ToString();

                        return bs;
                    }
                }
            }

            return null;
        }
    }
}
