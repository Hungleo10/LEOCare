using QLPhongKham.Models;
using System;
using System.Data;
using System.Data.SqlClient;

namespace QLPhongKham.DAL
{
    public partial class TaiKhoanDAL
    {
        /// <summary>
        /// Tạo tài khoản Bệnh nhân ở trạng thái chưa kích hoạt và hồ sơ liên kết.
        /// Tài khoản chỉ được kích hoạt sau khi OTP email đăng ký được xác thực.
        /// </summary>
        public bool ThemTaiKhoanVaHoSoBenhNhanChoXacMinh(
            TaiKhoanDTO tk,
            BenhNhanDTO bn,
            out int maTaiKhoan,
            out int maBenhNhan)
        {
            maTaiKhoan = 0;
            maBenhNhan = 0;

            if (tk == null || tk.VaiTro != "BenhNhan" || bn == null)
                return false;

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                OTPDAL.BatSetOptions(conn);

                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    try
                    {
                        // Khóa theo email và kiểm tra xung đột email đã xác minh
                        // trong cùng transaction để tránh đăng ký song song.
                        if (!KhoaEmailXacMinh(conn, tran, bn.Email) ||
                            EmailDaDuocXacMinhBoiTaiKhoanKhac(
                                conn, tran, bn.Email, 0))
                        {
                            tran.Rollback();
                            return false;
                        }

                        int? maTk = ThemTaiKhoanBenhNhan(conn, tran, tk);
                        if (!maTk.HasValue || maTk.Value <= 0)
                        {
                            tran.Rollback();
                            return false;
                        }

                        const string sqlBenhNhan = @"
                            INSERT INTO BenhNhan
                            (
                                MaTaiKhoan, HoTen, NgaySinh,
                                GioiTinh, SoDienThoai, Email, DiaChi
                            )
                            VALUES
                            (
                                @MaTaiKhoan, @HoTen, @NgaySinh,
                                @GioiTinh, @SoDienThoai, @Email, @DiaChi
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS int);";

                        int maBn;

                        using (SqlCommand cmd = new SqlCommand(sqlBenhNhan, conn, tran))
                        {
                            cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                                .Value = maTk.Value;
                            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 100)
                                .Value = bn.HoTen;
                            cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value =
                                bn.NgaySinh.HasValue
                                    ? (object)bn.NgaySinh.Value
                                    : DBNull.Value;
                            cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 10).Value =
                                string.IsNullOrWhiteSpace(bn.GioiTinh)
                                    ? (object)DBNull.Value
                                    : bn.GioiTinh;
                            cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 15).Value =
                                string.IsNullOrWhiteSpace(bn.SoDienThoai)
                                    ? (object)DBNull.Value
                                    : bn.SoDienThoai;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value =
                                string.IsNullOrWhiteSpace(bn.Email)
                                    ? (object)DBNull.Value
                                    : bn.Email;
                            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 200).Value =
                                string.IsNullOrWhiteSpace(bn.DiaChi)
                                    ? (object)DBNull.Value
                                    : bn.DiaChi;

                            object ketQua = cmd.ExecuteScalar();
                            maBn = ketQua == null || ketQua == DBNull.Value
                                ? 0
                                : Convert.ToInt32(ketQua);
                        }

                        if (maBn <= 0)
                        {
                            tran.Rollback();
                            return false;
                        }

                        tran.Commit();
                        maTaiKhoan = maTk.Value;
                        maBenhNhan = maBn;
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

        /// <summary>
        /// Tìm tài khoản Bệnh nhân đang chờ kích hoạt đăng ký.
        /// Chỉ trả về khi còn grant OTP đăng ký chưa bị hủy; nhờ đó không
        /// kích hoạt nhầm tài khoản đã bị Admin khóa (Admin khóa sẽ hủy OTP).
        /// </summary>
        public bool TimDangKyChuaHoanTat(
            string tenDangNhap,
            string email,
            out int maTaiKhoan,
            out int maBenhNhan)
        {
            maTaiKhoan = 0;
            maBenhNhan = 0;

            tenDangNhap = (tenDangNhap ?? "").Trim();
            email = (email ?? "").Trim();

            if (tenDangNhap.Length == 0 || email.Length == 0)
                return false;

            const string sql = @"
                SELECT TOP (2) tk.MaTaiKhoan, bn.MaBenhNhan
                FROM TaiKhoan tk
                INNER JOIN BenhNhan bn
                    ON bn.MaTaiKhoan = tk.MaTaiKhoan
                WHERE tk.TenDangNhap = @TenDangNhap
                  AND tk.VaiTro = N'BenhNhan'
                  AND tk.TrangThai = 0
                  AND tk.DaXoa = 0
                  AND tk.PhienBanPhien = 0
                  AND bn.Email = @Email
                  AND bn.EmailDaXacMinh IS NULL
                  AND bn.EmailXacMinhLuc IS NULL
                  AND EXISTS
                  (
                      SELECT 1
                      FROM YeuCauOTP y
                      WHERE y.MaTaiKhoan = tk.MaTaiKhoan
                        AND y.MaBenhNhan = bn.MaBenhNhan
                        AND y.VaiTro = N'BenhNhan'
                        AND y.MucDich = N'XacMinhEmail'
                        AND y.EmailNhan = @Email
                        AND y.DaHuy = 0
                        AND y.DaSuDung = 0
                  );";

            try
            {
                using (SqlConnection conn = KetNoi.TaoKetNoi())
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50)
                        .Value = tenDangNhap;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100)
                        .Value = email;

                    conn.Open();
                    OTPDAL.BatSetOptions(conn);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        maTaiKhoan = reader.GetInt32(0);
                        maBenhNhan = reader.GetInt32(1);

                        // Nhiều hồ sơ cùng khớp => không tự động tiếp tục.
                        if (reader.Read())
                        {
                            maTaiKhoan = 0;
                            maBenhNhan = 0;
                            return false;
                        }

                        return maTaiKhoan > 0 && maBenhNhan > 0;
                    }
                }
            }
            catch (Exception)
            {
                maTaiKhoan = 0;
                maBenhNhan = 0;
                return false;
            }
        }
    }
}
