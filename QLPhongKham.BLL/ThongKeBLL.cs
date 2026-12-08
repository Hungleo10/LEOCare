using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLPhongKham.DAL;
using QLPhongKham.Models;

namespace QLPhongKham.BLL
{
    public class ThongKeBLL
    {
        private ThongKeDAL thongKeDAL = new ThongKeDAL();

        public ThongKeDTO LayThongKeTongQuan()
        {
            return thongKeDAL.LayThongKeTongQuan();
        }
    }
}
