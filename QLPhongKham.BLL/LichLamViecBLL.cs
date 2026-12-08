using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class LichLamViecBLL
    {
        private LichLamViecDAL dal = new LichLamViecDAL();

        // 1. Lấy danh sách lịch làm việc
        public List<LichLamViecDTO> LayDanhSach()
        {
            return dal.LayDanhSach();
        }

        // 2. Thêm lịch làm việc
        public bool Them(LichLamViecDTO lich)
        {
            return KiemTraThongTin(lich) && dal.Them(lich);
        }

        public bool ThemLichLamViecChoAdmin(int maAdmin, LichLamViecDTO lich, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (!KiemTraThongTin(lich))
                throw new LoiNghiepVuHoSoAdmin("Thông tin lịch làm việc không hợp lệ.");

            return dal.ThemLichLamViecChoAdmin(maAdmin, lich, out daBatDauCommit);
        }

        // 3. Cập nhật lịch làm việc
        public bool CapNhat(LichLamViecDTO lich)
        {
            return KiemTraThongTin(lich) && lich.MaLichLamViec > 0 && dal.CapNhat(lich);
        }

        public bool CapNhatLichLamViecChoAdmin(int maAdmin, LichLamViecDTO lich, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (lich == null || lich.MaLichLamViec <= 0)
                throw new LoiNghiepVuHoSoAdmin("Mã lịch làm việc không hợp lệ.");
            if (!KiemTraThongTin(lich))
                throw new LoiNghiepVuHoSoAdmin("Thông tin lịch làm việc không hợp lệ.");

            return dal.CapNhatLichLamViecChoAdmin(maAdmin, lich, out daBatDauCommit);
        }

        // 4. Xóa lịch làm việc
        public bool Xoa(int maLichLamViec)
        {
            if (maLichLamViec <= 0)
                return false;

            return dal.Xoa(maLichLamViec);
        }

        public bool XoaLichLamViecChoAdmin(int maAdmin, int maLichLamViec, out bool daBatDauCommit)
        {
            daBatDauCommit = false;
            if (maLichLamViec <= 0)
                throw new LoiNghiepVuHoSoAdmin("Mã lịch làm việc không hợp lệ.");

            return dal.XoaLichLamViecChoAdmin(maAdmin, maLichLamViec, out daBatDauCommit);
        }

        private bool KiemTraThongTin(LichLamViecDTO lich)
        {
            return lich != null && lich.MaBacSi > 0 &&
                lich.NgayLam != DateTime.MinValue && lich.GioBatDau >= TimeSpan.Zero &&
                lich.GioKetThuc < TimeSpan.FromDays(1) && lich.GioBatDau < lich.GioKetThuc;
        }

        public List<LichLamViecDTO> LayTheoBacSiVaNgay(
            int maBacSi,
            DateTime ngayKham)
        {
            // Kiểm tra mã bác sĩ hợp lệ
            if (maBacSi <= 0)
            {
                return new List<LichLamViecDTO>();
            }

            // Kiểm tra ngày khám hợp lệ
            if (ngayKham == DateTime.MinValue)
            {
                return new List<LichLamViecDTO>();
            }

            // Gọi DAL để lấy lịch làm việc
            return new LichLamViecDAL().LayTheoBacSiVaNgay(
                maBacSi,
                ngayKham
            );
        }

        public List<TimeSpan> LayGioKhamConTrong(
            int maBacSi,
            DateTime ngayKham, int maBenhNhan = 0)
        {
            List<TimeSpan> gioConTrong = new List<TimeSpan>();

            if (maBacSi <= 0 || ngayKham.Date < DateTime.Today)
            {
                return gioConTrong;
            }

            // Lấy lịch làm việc của bác sĩ trong ngày
            List<LichLamViecDTO> danhSachLich =
                LayTheoBacSiVaNgay(maBacSi, ngayKham);

            LichHenDAL lichHenDAL = new LichHenDAL();

            foreach (LichLamViecDTO lich in danhSachLich)
            {
                TimeSpan gio = lich.GioBatDau;

                while (LichLamViecDAL.LaSlotHopLe(lich, gio))
                {
                    DateTime thoiDiemKham = ngayKham.Date.Add(gio);

                    // Không hiển thị giờ đã qua
                    if (thoiDiemKham > DateTime.Now)
                    {
                        // Kiểm tra giờ này đã có người đặt chưa
                        // Kiểm tra khung giờ có chồng lấn với lịch hẹn đã có không
                        bool daDuocDat = lichHenDAL.KiemTraChongLanGioKham(
                            maBacSi,
                            ngayKham,
                            gio,
                            maBenhNhan: maBenhNhan
                        );

                        if (!daDuocDat && !gioConTrong.Contains(gio))
                        {
                            gioConTrong.Add(gio);
                        }
                    }

                    gio = gio.Add(LichLamViecDAL.ThoiLuongKham);
                }
            }

            gioConTrong.Sort();

            return gioConTrong;
        }

        public List<LichLamViecDTO> LayTheoBacSi(int maBacSi)
        {
            if (maBacSi <= 0)
            {
                return new List<LichLamViecDTO>();
            }

            return dal.LayDanhSach()
                      .Where(lich => lich.MaBacSi == maBacSi)
                      .OrderBy(lich => lich.NgayLam)
                      .ThenBy(lich => lich.GioBatDau)
                      .ToList();
        }


    }
}
