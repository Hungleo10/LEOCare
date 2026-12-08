using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace QLPhongKham.DAL
{
    public class KetNoi
    {
        public static SqlConnection TaoKetNoi()
        {
            string chuoiKetNoi =
                ConfigurationManager
                .ConnectionStrings["QLPhongKham"]
                .ConnectionString;

            return new SqlConnection(chuoiKetNoi);
        }
    }
}
