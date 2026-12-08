using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class ChuyenKhoaBLL
    {
        private ChuyenKhoaDAL chuyenKhoaDAL = new ChuyenKhoaDAL();

        public List<ChuyenKhoaDTO> LayDanhSach()
        {
            return chuyenKhoaDAL.LayDanhSach();
        }
        public ChuyenKhoaDTO LayTheoMa(int maChuyenKhoa)
        {
            if (maChuyenKhoa <= 0)
            {
                return null;
            }

            return chuyenKhoaDAL.LayTheoMa(maChuyenKhoa);
        }

        public bool Them(ChuyenKhoaDTO ck)
        {
            if (ck == null ||
                string.IsNullOrWhiteSpace(ck.TenChuyenKhoa))
            {
                return false;
            }

            ck.TenChuyenKhoa = ck.TenChuyenKhoa.Trim();

            if (!string.IsNullOrWhiteSpace(ck.MoTa))
            {
                ck.MoTa = ck.MoTa.Trim();
            }

            return chuyenKhoaDAL.Them(ck);
        }
        public bool CapNhat(ChuyenKhoaDTO ck)
        {
            if (ck == null ||
                ck.MaChuyenKhoa <= 0 ||
                string.IsNullOrWhiteSpace(ck.TenChuyenKhoa))
            {
                return false;
            }

            ck.TenChuyenKhoa = ck.TenChuyenKhoa.Trim();

            if (!string.IsNullOrWhiteSpace(ck.MoTa))
            {
                ck.MoTa = ck.MoTa.Trim();
            }

            return chuyenKhoaDAL.CapNhat(ck);

        }
        public bool Xoa(int maChuyenKhoa)
        {
            if (maChuyenKhoa <= 0)
            {
                return false;
            }

            return chuyenKhoaDAL.Xoa(maChuyenKhoa);
        }
        public int DemSoLuong()
        {
            ChuyenKhoaDAL dal = new ChuyenKhoaDAL();
            return dal.DemSoLuong();
        }
    }
}
