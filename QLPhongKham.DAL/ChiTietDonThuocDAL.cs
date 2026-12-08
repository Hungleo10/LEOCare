using QLPhongKham.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLPhongKham.DAL
{
    public class ChiTietDonThuocDAL
    {
        public List<ChiTietDonThuocDTO> LayDanhSach(int maDonThuoc)
        {
            List<ChiTietDonThuocDTO> danhSach =
                new List<ChiTietDonThuocDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"SELECT MaChiTiet, MaDonThuoc,
                                      MaThuoc, SoLuong, CachDung
                               FROM ChiTietDonThuoc
                               WHERE MaDonThuoc = @MaDonThuoc
                               ORDER BY MaChiTiet";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                    .Value = maDonThuoc;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ChiTietDonThuocDTO chiTiet =
                            new ChiTietDonThuocDTO
                            {
                                MaChiTiet = Convert.ToInt32(reader["MaChiTiet"]),
                                MaDonThuoc = Convert.ToInt32(reader["MaDonThuoc"]),
                                MaThuoc = Convert.ToInt32(reader["MaThuoc"]),
                                SoLuong = Convert.ToInt32(reader["SoLuong"]),
                                CachDung = reader["CachDung"] == DBNull.Value
                                    ? null
                                    : reader["CachDung"].ToString()
                            };

                        danhSach.Add(chiTiet);
                    }
                }
            }

            return danhSach;
        }

        // Thêm thuốc vào đơn
        // Thêm thuốc vào đơn và tự động cập nhật tồn kho
        public bool Them(ChiTietDonThuocDTO chiTiet)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Bước 1: Kiểm tra và trừ số lượng tồn kho
                        string sqlTruKho = @"
                            UPDATE Thuoc
                            SET SoLuongTon = SoLuongTon - @SoLuong
                            WHERE MaThuoc = @MaThuoc
                              AND SoLuongTon >= @SoLuong";

                        using (SqlCommand cmdTruKho = new SqlCommand(
                            sqlTruKho, conn, transaction))
                        {
                            cmdTruKho.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaThuoc;

                            cmdTruKho.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            int ketQuaTruKho = cmdTruKho.ExecuteNonQuery();

                            if (ketQuaTruKho == 0)
                            {
                                throw new Exception(
                                    "Thuốc không tồn tại hoặc số lượng tồn kho không đủ!");
                            }
                        }

                        // Bước 2: Thêm thuốc vào chi tiết đơn thuốc
                        string sqlThem = @"
                            INSERT INTO ChiTietDonThuoc
                            (MaDonThuoc, MaThuoc, SoLuong, CachDung, DonGia)
                            SELECT @MaDonThuoc, MaThuoc, @SoLuong, @CachDung, Gia
                            FROM Thuoc WHERE MaThuoc = @MaThuoc";

                        using (SqlCommand cmdThem = new SqlCommand(
                            sqlThem, conn, transaction))
                        {
                            cmdThem.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaDonThuoc;

                            cmdThem.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaThuoc;

                            cmdThem.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            cmdThem.Parameters.Add("@CachDung", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(chiTiet.CachDung)
                                    ? (object)DBNull.Value
                                    : chiTiet.CachDung;

                            if (cmdThem.ExecuteNonQuery() != 1)
                                return false;
                        }

                        // Bước 3: Xác nhận cả hai thao tác
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        // Nếu có lỗi, hoàn tác cả hai thao tác
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool ThemThuocChoBacSi(
            ChiTietDonThuocDTO chiTiet,
            int maTaiKhoan)
        {
            if (chiTiet == null ||
                chiTiet.MaDonThuoc <= 0 ||
                chiTiet.MaThuoc <= 0 ||
                chiTiet.SoLuong <= 0 ||
                maTaiKhoan <= 0)
            {
                throw new ArgumentException(
                    "Thông tin thêm thuốc không hợp lệ.");
            }

            if (!string.IsNullOrWhiteSpace(chiTiet.CachDung) &&
                chiTiet.CachDung.Length > 1000)
            {
                throw new ArgumentException(
                    "Cách dùng không được vượt quá 1000 ký tự.");
            }

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        DonThuocDAL.KhoaDonThuocBanNhap(
                            conn, transaction, chiTiet.MaDonThuoc, maTaiKhoan);

                        // Bước 2: Kiểm tra và trừ tồn kho
                        string sqlTruKho = @"
                            UPDATE Thuoc
                            SET SoLuongTon = SoLuongTon - @SoLuong
                            WHERE MaThuoc = @MaThuoc
                              AND SoLuongTon >= @SoLuong";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlTruKho, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaThuoc;

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new LoiNghiepVuDonThuoc(
                                    "Thuốc không tồn tại hoặc số lượng tồn kho không đủ.");
                            }
                        }

                        // Bước 3: Thêm chi tiết đơn thuốc
                        string sqlThem = @"
                            INSERT INTO ChiTietDonThuoc (MaDonThuoc, MaThuoc, SoLuong, CachDung, DonGia)
                            SELECT @MaDonThuoc, MaThuoc, @SoLuong, @CachDung, Gia
                            FROM Thuoc WHERE MaThuoc = @MaThuoc";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlThem, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaDonThuoc;

                            cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                .Value = chiTiet.MaThuoc;

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            cmd.Parameters.Add("@CachDung",
                                SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(
                                    chiTiet.CachDung)
                                    ? (object)DBNull.Value
                                    : chiTiet.CachDung.Trim();

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("Không thể lưu dòng thuốc.");
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch when (transaction.Connection != null)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        // Cập nhật chi tiết đơn thuốc
        public bool CapNhat(ChiTietDonThuocDTO chiTiet)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Bước 1: Lấy số lượng cũ và mã thuốc
                        // Đồng thời khóa bản ghi để tránh cập nhật đồng thời.
                        string sqlLayThongTin = @"
                    SELECT MaThuoc, SoLuong
                    FROM ChiTietDonThuoc WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaChiTiet = @MaChiTiet";

                        int maThuoc;
                        int soLuongCu;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlLayThongTin, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = chiTiet.MaChiTiet;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new Exception(
                                        "Chi tiết đơn thuốc không tồn tại!");
                                }

                                maThuoc = Convert.ToInt32(reader["MaThuoc"]);
                                soLuongCu = Convert.ToInt32(reader["SoLuong"]);
                            }
                        }

                        // Bước 2: Tính chênh lệch số lượng
                        int chenhLech = chiTiet.SoLuong - soLuongCu;

                        // Bước 3: Điều chỉnh tồn kho
                        bool doiThuoc = chiTiet.MaThuoc > 0 && chiTiet.MaThuoc != maThuoc;
                        if (doiThuoc)
                            DoiThuocTrongKho(conn, transaction, maThuoc, soLuongCu, chiTiet);
                        else if (chenhLech > 0)
                        {
                            // Tăng số lượng thuốc: trừ thêm tồn kho
                            string sqlTruKho = @"
                        UPDATE Thuoc
                        SET SoLuongTon = SoLuongTon - @SoLuong
                        WHERE MaThuoc = @MaThuoc
                          AND SoLuongTon >= @SoLuong";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlTruKho, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                    .Value = maThuoc;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = chenhLech;

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    throw new Exception(
                                        "Số lượng thuốc tồn kho không đủ!");
                                }
                            }
                        }
                        else if (chenhLech < 0)
                        {
                            // Giảm số lượng thuốc: hoàn lại tồn kho
                            string sqlHoanKho = @"
                        UPDATE Thuoc
                        SET SoLuongTon = SoLuongTon + @SoLuong
                        WHERE MaThuoc = @MaThuoc";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlHoanKho, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                    .Value = maThuoc;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = -chenhLech;

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    throw new Exception(
                                        "Không thể cập nhật số lượng tồn kho!");
                                }
                            }
                        }

                        // Bước 4: Cập nhật chi tiết đơn thuốc
                        string sqlCapNhat = @"
                    UPDATE ChiTietDonThuoc
                    SET DonGia = CASE WHEN MaThuoc <> @MaThuocMoi
                                      THEN (SELECT Gia FROM Thuoc WHERE MaThuoc = @MaThuocMoi)
                                      ELSE DonGia END,
                        MaThuoc = @MaThuocMoi,
                        SoLuong = @SoLuong,
                        CachDung = @CachDung
                    WHERE MaChiTiet = @MaChiTiet";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlCapNhat, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = chiTiet.MaChiTiet;

                            cmd.Parameters.Add("@MaThuocMoi", SqlDbType.Int)
                                .Value = doiThuoc ? chiTiet.MaThuoc : maThuoc;
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            cmd.Parameters.Add("@CachDung", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(chiTiet.CachDung)
                                    ? (object)DBNull.Value
                                    : chiTiet.CachDung;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception(
                                    "Không thể cập nhật chi tiết đơn thuốc!");
                            }
                        }

                        // Bước 5: Hoàn tất giao dịch
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public bool CapNhatThuocChoBacSi(
            ChiTietDonThuocDTO chiTiet,
            int maTaiKhoan, int? maThuocLucMoForm = null)
        {
            if (chiTiet == null ||
                chiTiet.MaDonThuoc <= 0 ||
                chiTiet.MaChiTiet <= 0 ||
                chiTiet.MaThuoc < 0 ||
                chiTiet.SoLuong <= 0 ||
                maTaiKhoan <= 0)
            {
                throw new ArgumentException(
                    "Thông tin cập nhật thuốc không hợp lệ.");
            }

            if (!string.IsNullOrWhiteSpace(chiTiet.CachDung) &&
                chiTiet.CachDung.Trim().Length > 1000)
            {
                throw new ArgumentException(
                    "Cách dùng không được vượt quá 1000 ký tự.");
            }

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        DonThuocDAL.KhoaDonThuocBanNhap(
                            conn, transaction, chiTiet.MaDonThuoc, maTaiKhoan);
                        KhoaDongThuoc(conn, transaction, chiTiet.MaDonThuoc, chiTiet.MaChiTiet,
                            out int maThuoc, out int soLuongCu);
                        if (maThuocLucMoForm.HasValue && maThuocLucMoForm.Value != maThuoc)
                            throw new LoiNghiepVuDonThuoc("Loại thuốc trên dòng này đã thay đổi. Vui lòng mở lại dòng thuốc.");

                        // Bước 2: Tính chênh lệch
                        int chenhLech =
                            chiTiet.SoLuong - soLuongCu;

                        // Bước 3: Điều chỉnh tồn kho
                        bool doiThuoc = chiTiet.MaThuoc > 0 && chiTiet.MaThuoc != maThuoc;
                        if (doiThuoc)
                            DoiThuocTrongKho(conn, transaction, maThuoc, soLuongCu, chiTiet);
                        else if (chenhLech > 0)
                        {
                            string sqlTruKho = @"
                                UPDATE Thuoc
                                SET SoLuongTon = SoLuongTon - @SoLuong
                                WHERE MaThuoc = @MaThuoc
                                  AND SoLuongTon >= @SoLuong";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlTruKho, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                    .Value = maThuoc;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = chenhLech;

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    throw new LoiNghiepVuDonThuoc(
                                        "Số lượng thuốc tồn kho không đủ.");
                                }
                            }
                        }
                        else if (chenhLech < 0)
                        {
                            string sqlHoanKho = @"
                                UPDATE Thuoc
                                SET SoLuongTon = SoLuongTon + @SoLuong
                                WHERE MaThuoc = @MaThuoc";

                            using (SqlCommand cmd = new SqlCommand(
                                sqlHoanKho, conn, transaction))
                            {
                                cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                    .Value = maThuoc;

                                cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                    .Value = -chenhLech;

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    throw new InvalidOperationException(
                                        "Không thể hoàn trả thuốc vào kho.");
                                }
                            }
                        }

                        // Bước 4: Cập nhật chi tiết đơn thuốc
                        string sqlCapNhat = @"
                            UPDATE ChiTietDonThuoc
                            SET DonGia = CASE WHEN MaThuoc <> @MaThuocMoi
                                              THEN (SELECT Gia FROM Thuoc WHERE MaThuoc = @MaThuocMoi)
                                              ELSE DonGia END,
                                MaThuoc = @MaThuocMoi,
                                SoLuong = @SoLuong,
                                CachDung = @CachDung
                            WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlCapNhat, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = chiTiet.MaChiTiet;
                            cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = chiTiet.MaDonThuoc;

                            cmd.Parameters.Add("@MaThuocMoi", SqlDbType.Int)
                                .Value = doiThuoc ? chiTiet.MaThuoc : maThuoc;
                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = chiTiet.SoLuong;

                            cmd.Parameters.Add("@CachDung",
                                SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(
                                    chiTiet.CachDung)
                                    ? (object)DBNull.Value
                                    : chiTiet.CachDung.Trim();

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "Không thể cập nhật chi tiết đơn thuốc.");
                            }
                        }

                        // Bước 5: Hoàn tất giao dịch
                        transaction.Commit();

                        return true;
                    }
                    catch when (transaction.Connection != null)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        private static void DoiThuocTrongKho(SqlConnection conn, SqlTransaction tran,
            int maThuocCu, int soLuongCu, ChiTietDonThuocDTO chiTiet)
        {
            // Đổi thuốc khóa hai dòng theo thứ tự mã thuốc.
            const string sql = @"
                UPDATE Thuoc SET SoLuongTon = SoLuongTon + @ChenhLech
                WHERE MaThuoc = @MaThuoc AND SoLuongTon >= -@ChenhLech";
            using (var cmd = new SqlCommand(sql, conn, tran))
            {
                var maThuoc = cmd.Parameters.Add("@MaThuoc", SqlDbType.Int);
                var chenhLech = cmd.Parameters.Add("@ChenhLech", SqlDbType.Int);
                bool thuocCuTruoc = maThuocCu < chiTiet.MaThuoc;
                maThuoc.Value = thuocCuTruoc ? maThuocCu : chiTiet.MaThuoc;
                chenhLech.Value = thuocCuTruoc ? soLuongCu : -chiTiet.SoLuong;
                if (cmd.ExecuteNonQuery() != 1)
                    throw new LoiNghiepVuDonThuoc("Không thể đổi thuốc: thuốc không tồn tại hoặc không đủ tồn kho.");

                maThuoc.Value = thuocCuTruoc ? chiTiet.MaThuoc : maThuocCu;
                chenhLech.Value = thuocCuTruoc ? -chiTiet.SoLuong : soLuongCu;
                if (cmd.ExecuteNonQuery() != 1)
                    throw new LoiNghiepVuDonThuoc("Không thể đổi thuốc: thuốc không tồn tại hoặc không đủ tồn kho.");
            }
        }

        // Xóa chi tiết đơn thuốc
        public bool Xoa(int maChiTiet)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Bước 1: Lấy thông tin thuốc trong chi tiết đơn
                        string sqlLayThongTin = @"
                            SELECT MaThuoc, SoLuong
                            FROM ChiTietDonThuoc WITH (UPDLOCK, HOLDLOCK)
                            WHERE MaChiTiet = @MaChiTiet";

                        int maThuoc;
                        int soLuong;

                        using (SqlCommand cmd = new SqlCommand(
                            sqlLayThongTin, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = maChiTiet;

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                {
                                    throw new Exception(
                                        "Chi tiết đơn thuốc không tồn tại!");
                                }

                                maThuoc = Convert.ToInt32(reader["MaThuoc"]);
                                soLuong = Convert.ToInt32(reader["SoLuong"]);
                            }
                        }

                        // Bước 2: Hoàn trả thuốc vào kho
                        string sqlHoanKho = @"
                            UPDATE Thuoc
                            SET SoLuongTon = SoLuongTon + @SoLuong
                            WHERE MaThuoc = @MaThuoc";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoanKho, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaThuoc", SqlDbType.Int)
                                .Value = maThuoc;

                            cmd.Parameters.Add("@SoLuong", SqlDbType.Int)
                                .Value = soLuong;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception(
                                    "Không thể hoàn trả thuốc vào kho!");
                            }
                        }

                        // Bước 3: Xóa chi tiết đơn thuốc
                        string sqlXoa = @"
                            DELETE FROM ChiTietDonThuoc
                            WHERE MaChiTiet = @MaChiTiet";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlXoa, conn, transaction))
                        {
                            cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int)
                                .Value = maChiTiet;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new Exception(
                                    "Không thể xóa chi tiết đơn thuốc!");
                            }
                        }

                        // Bước 4: Hoàn tất giao dịch
                        transaction.Commit();

                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public bool XoaThuocChoBacSi(
            int maChiTiet,
            int maTaiKhoan)
        {
            return XoaThuocChoBacSiTrongDon(null, maChiTiet, maTaiKhoan);
        }

        public bool XoaThuocChoBacSi(int maDonThuoc, int maChiTiet, int maTaiKhoan)
        {
            return XoaThuocChoBacSiTrongDon(maDonThuoc, maChiTiet, maTaiKhoan);
        }

        private bool XoaThuocChoBacSiTrongDon(int? maDonThuoc, int maChiTiet, int maTaiKhoan)
        {
            if (maChiTiet <= 0 || maTaiKhoan <= 0 || (maDonThuoc.HasValue && maDonThuoc.Value <= 0))
            {
                throw new ArgumentException(
                    "Thông tin xóa thuốc không hợp lệ.");
            }

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();

                using (SqlTransaction transaction =
                    conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int maDon = maDonThuoc ?? TimDonCuaDongThuoc(conn, transaction, maChiTiet);
                        DonThuocDAL.KhoaDonThuocBanNhap(conn, transaction, maDon, maTaiKhoan);
                        KhoaDongThuoc(conn, transaction, maDon, maChiTiet, out int maThuoc, out int soLuong);

                        // Bước 2: Hoàn trả số lượng thuốc vào kho.
                        string sqlHoanKho = @"
                    UPDATE Thuoc
                    SET SoLuongTon = SoLuongTon + @SoLuong
                    WHERE MaThuoc = @MaThuoc";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlHoanKho, conn, transaction))
                        {
                            cmd.Parameters.Add(
                                "@MaThuoc", SqlDbType.Int)
                                .Value = maThuoc;

                            cmd.Parameters.Add(
                                "@SoLuong", SqlDbType.Int)
                                .Value = soLuong;

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                throw new InvalidOperationException(
                                    "Không thể hoàn trả thuốc vào kho.");
                            }
                        }

                        // Bước 3: Xóa chi tiết đơn thuốc.
                        string sqlXoa = @"
                            DELETE FROM ChiTietDonThuoc
                            WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc";

                        using (SqlCommand cmd = new SqlCommand(
                            sqlXoa, conn, transaction))
                        {
                            cmd.Parameters.Add(
                                "@MaChiTiet", SqlDbType.Int)
                                .Value = maChiTiet;
                            cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDon;

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "Không thể xóa chi tiết đơn thuốc.");
                            }
                        }

                        // Bước 4: Xác nhận giao dịch.
                        transaction.Commit();

                        return true;
                    }
                    catch when (transaction.Connection != null)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Chỉ dùng cho API cũ. Kết quả tìm đơn được kiểm tra lại sau khi khóa đơn.
        private static int TimDonCuaDongThuoc(SqlConnection conn, SqlTransaction tran, int maChiTiet)
        {
            const string sql = @"
                SELECT MaDonThuoc FROM ChiTietDonThuoc WITH (READCOMMITTED)
                WHERE MaChiTiet = @MaChiTiet";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                object maDon = cmd.ExecuteScalar();
                if (maDon == null || maDon == DBNull.Value)
                    throw new UnauthorizedAccessException();

                return Convert.ToInt32(maDon);
            }
        }

        private static void KhoaDongThuoc(
            SqlConnection conn, SqlTransaction tran, int maDonThuoc, int maChiTiet,
            out int maThuoc, out int soLuong)
        {
            const string sql = @"
                SELECT MaThuoc, SoLuong FROM ChiTietDonThuoc WITH (UPDLOCK, HOLDLOCK)
                WHERE MaChiTiet = @MaChiTiet AND MaDonThuoc = @MaDonThuoc";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaChiTiet", SqlDbType.Int).Value = maChiTiet;
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = maDonThuoc;
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new UnauthorizedAccessException();

                    maThuoc = Convert.ToInt32(reader["MaThuoc"]);
                    soLuong = Convert.ToInt32(reader["SoLuong"]);
                }
            }
        }

        public List<ChiTietDonThuocHienThiDTO> LayDanhSachHienThi(int maDonThuoc)
        {
            List<ChiTietDonThuocHienThiDTO> danhSach =
                new List<ChiTietDonThuocHienThiDTO>();

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                string sql = @"
                    SELECT
                        ct.MaChiTiet,
                        ct.MaDonThuoc,
                        ct.MaThuoc,
                        t.TenThuoc,
                        t.DonViTinh,
                        ct.DonGia,
                        ct.SoLuong,
                        ct.CachDung
                    FROM ChiTietDonThuoc ct
                    INNER JOIN Thuoc t
                        ON ct.MaThuoc = t.MaThuoc
                    WHERE ct.MaDonThuoc = @MaDonThuoc
                    ORDER BY ct.MaChiTiet";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaDonThuoc", maDonThuoc);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            danhSach.Add(new ChiTietDonThuocHienThiDTO
                            {
                                MaChiTiet = Convert.ToInt32(reader["MaChiTiet"]),
                                MaDonThuoc = Convert.ToInt32(reader["MaDonThuoc"]),
                                MaThuoc = Convert.ToInt32(reader["MaThuoc"]),
                                TenThuoc = reader["TenThuoc"].ToString(),
                                DonViTinh = reader["DonViTinh"].ToString(),
                                DonGia = reader["DonGia"] as decimal?,
                                SoLuong = Convert.ToInt32(reader["SoLuong"]),
                                CachDung = reader["CachDung"] == DBNull.Value
                                    ? ""
                                    : reader["CachDung"].ToString()
                            });
                        }
                    }
                }
            }

            return danhSach;
        }

        public List<ChiTietDonThuocHienThiDTO> LayDanhSachChoBenhNhan(
            int maDonThuoc, int maTaiKhoan)
        {
            using (SqlConnection conn = KetNoi.TaoKetNoi())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    int maBenhNhan = LichHenDAL.XacMinhNguoiThaoTac(conn, tran, maTaiKhoan, "BenhNhan");
                    var danhSach = LayChiTietDonDaHoanTat(conn, tran, maDonThuoc, maBenhNhan);
                    tran.Commit();
                    return danhSach;
                }
            }
        }

        internal static List<ChiTietDonThuocHienThiDTO> LayChiTietDonDaHoanTat(
            SqlConnection conn, SqlTransaction tran, int maDonThuoc, int maBenhNhan)
        {
            List<ChiTietDonThuocHienThiDTO> danhSach =
                new List<ChiTietDonThuocHienThiDTO>();

            string sql = @"
        SELECT
            ct.MaChiTiet,
            ct.MaDonThuoc,
            ct.MaThuoc,
            t.TenThuoc,
            t.DonViTinh,
            ct.DonGia,
            ct.SoLuong,
            ct.CachDung
        FROM ChiTietDonThuoc ct
        INNER JOIN Thuoc t
            ON ct.MaThuoc = t.MaThuoc
        INNER JOIN DonThuoc dt
            ON ct.MaDonThuoc = dt.MaDonThuoc
        INNER JOIN PhieuKham pk
            ON dt.MaPhieuKham = pk.MaPhieuKham
        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen
        WHERE ct.MaDonThuoc = @MaDonThuoc
          AND lh.MaBenhNhan = @MaBenhNhan
          AND dt.TrangThai = N'HoanTat'
        ORDER BY ct.MaChiTiet";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                    .Value = maDonThuoc;

                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int)
                    .Value = maBenhNhan;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new ChiTietDonThuocHienThiDTO
                        {
                            MaChiTiet =
                                Convert.ToInt32(reader["MaChiTiet"]),

                            MaDonThuoc =
                                Convert.ToInt32(reader["MaDonThuoc"]),

                            MaThuoc =
                                Convert.ToInt32(reader["MaThuoc"]),

                            TenThuoc =
                                reader["TenThuoc"].ToString(),

                            DonViTinh =
                                reader["DonViTinh"].ToString(),

                            DonGia = reader["DonGia"] as decimal?,

                            SoLuong =
                                Convert.ToInt32(reader["SoLuong"]),

                            CachDung = reader["CachDung"] == DBNull.Value
                                ? ""
                                : reader["CachDung"].ToString()
                        });
                    }
                }
            }

            return danhSach;
        }

        public List<ChiTietDonThuocHienThiDTO> LayChiTietChoBacSi(
            int maDonThuoc,
            int maTaiKhoan)
        {
            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
                return new List<ChiTietDonThuocHienThiDTO>();

            try
            {
                return BenhNhanDAL.DocChoBacSi(maTaiKhoan, (conn, tran, maBacSi) =>
                    DocChiTietChoBacSi(conn, tran, maBacSi, maDonThuoc: maDonThuoc));
            }
            catch (UnauthorizedAccessException)
            {
                // Giữ hợp đồng trả danh sách rỗng cho luồng kê đơn.
                return new List<ChiTietDonThuocHienThiDTO>();
            }
        }

        internal static List<ChiTietDonThuocHienThiDTO> DocChiTietChoBacSi(
            SqlConnection conn, SqlTransaction tran, int maBacSi,
            int? maBenhNhan = null, int? maDonThuoc = null)
        {
            if (!maBenhNhan.HasValue && !maDonThuoc.HasValue)
                throw new ArgumentException("Cần mã bệnh nhân hoặc mã đơn thuốc.");

            var danhSach = new List<ChiTietDonThuocHienThiDTO>();
            string sql = @"
        SELECT
            ct.MaChiTiet,
            ct.MaDonThuoc,
            ct.MaThuoc,
            t.TenThuoc,
            t.DonViTinh,
            ct.SoLuong,
            ct.CachDung,
            ct.DonGia
        FROM ChiTietDonThuoc ct
        INNER JOIN DonThuoc dt
            ON ct.MaDonThuoc = dt.MaDonThuoc
        INNER JOIN PhieuKham pk
            ON dt.MaPhieuKham = pk.MaPhieuKham
        INNER JOIN LichHen lh
            ON pk.MaLichHen = lh.MaLichHen
        INNER JOIN Thuoc t
            ON ct.MaThuoc = t.MaThuoc
        WHERE lh.MaBacSi = @MaBacSi
          AND (@MaBenhNhan IS NULL OR lh.MaBenhNhan = @MaBenhNhan)
          AND (@MaDonThuoc IS NULL OR dt.MaDonThuoc = @MaDonThuoc)
          AND lh.TrangThai = N'Đã hoàn thành'
        ORDER BY ct.MaDonThuoc, ct.MaChiTiet";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.Add("@MaBacSi", SqlDbType.Int).Value = maBacSi;
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.Int).Value = (object)maBenhNhan ?? DBNull.Value;
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int).Value = (object)maDonThuoc ?? DBNull.Value;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new ChiTietDonThuocHienThiDTO
                        {
                            MaChiTiet = Convert.ToInt32(
                                reader["MaChiTiet"]),

                            MaDonThuoc = Convert.ToInt32(
                                reader["MaDonThuoc"]),

                            MaThuoc = Convert.ToInt32(
                                reader["MaThuoc"]),

                            TenThuoc = reader["TenThuoc"].ToString(),

                            DonViTinh = reader["DonViTinh"].ToString(),

                            DonGia = reader["DonGia"] as decimal?,

                            SoLuong = Convert.ToInt32(
                                reader["SoLuong"]),

                            CachDung = reader["CachDung"].ToString()

                            
                        });
                    }
                }
            }

            return danhSach;
        }
        public List<ChiTietDonThuocHienThiDTO> LayChiTietChoAdmin(
    int maDonThuoc,
    int maTaiKhoan)
        {
            List<ChiTietDonThuocHienThiDTO> danhSach =
                new List<ChiTietDonThuocHienThiDTO>();

            if (maDonThuoc <= 0 || maTaiKhoan <= 0)
            {
                return danhSach;
            }

            string sql = @"
        SELECT
            ct.MaChiTiet,
            ct.MaDonThuoc,
            ct.MaThuoc,
            t.TenThuoc,
            t.DonViTinh,
            ct.DonGia,
            ct.SoLuong,
            ct.CachDung
        FROM ChiTietDonThuoc ct
        INNER JOIN Thuoc t
            ON ct.MaThuoc = t.MaThuoc
        WHERE ct.MaDonThuoc = @MaDonThuoc
          AND EXISTS
          (
              SELECT 1
              FROM TaiKhoan tk
              WHERE tk.MaTaiKhoan = @MaTaiKhoan
                AND tk.VaiTro = N'Admin'
          )
        ORDER BY ct.MaChiTiet";

            using (SqlConnection conn = KetNoi.TaoKetNoi())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaDonThuoc", SqlDbType.Int)
                    .Value = maDonThuoc;

                cmd.Parameters.Add("@MaTaiKhoan", SqlDbType.Int)
                    .Value = maTaiKhoan;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new ChiTietDonThuocHienThiDTO
                        {
                            MaChiTiet = Convert.ToInt32(
                                reader["MaChiTiet"]),

                            MaDonThuoc = Convert.ToInt32(
                                reader["MaDonThuoc"]),

                            MaThuoc = Convert.ToInt32(
                                reader["MaThuoc"]),

                            TenThuoc =
                                reader["TenThuoc"].ToString(),

                            DonViTinh =
                                reader["DonViTinh"].ToString(),

                            DonGia = reader["DonGia"] as decimal?,

                            SoLuong = Convert.ToInt32(
                                reader["SoLuong"]),

                            CachDung = reader["CachDung"] == DBNull.Value
                                ? ""
                                : reader["CachDung"].ToString()
                        });
                    }
                }
            }

            return danhSach;
        }
    }
}
