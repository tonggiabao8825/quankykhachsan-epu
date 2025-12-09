using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.database
{
    public class DBConnect
    {
        // THAY ĐỔI CHUỖI 
        private string strConn = "Data Source=DESKTOP-KC4B8TP\\SQLEXPRESS;Initial Catalog=QLKS-epu;Integrated Security=True;Connect Timeout=30;Encrypt=True;TrustServerCertificate=True";

        // Phương thức trả về đối tượng SqlConnection đã sẵn sàng
        public SqlConnection GetConnection()
        {
            return new SqlConnection(strConn);
        }

        //  Hàm test kết nối 
        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

    }
}

