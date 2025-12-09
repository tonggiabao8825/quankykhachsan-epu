using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.controller
{
    public class ChiTietDichVuController
    {
        public bool AddChiTietDichVu(int mhd,int mdv,int ght)
        {
            string sql = "INSERT INTO Tbl_ChiTietDichVu (MaHoaDon, MaDichVu, GiaDichVuHT) " +
                         "VALUES (@maHoaDon, @maDichVu, @giaDichVuHT)";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maHoaDon", mhd);
                        cmd.Parameters.AddWithValue("@maDichVu",mdv);
                        cmd.Parameters.AddWithValue("@giaDichVuHT",ght);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return false;
            }
        }
    }
}
