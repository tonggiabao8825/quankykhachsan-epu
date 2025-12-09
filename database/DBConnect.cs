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
        private string strConn = "Data Source=MSI\\XUANTUNG;" +
            "Initial Catalog=QuanLyKhachSan;" +
            "Integrated Security=True;" +
            "Encrypt=True";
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

