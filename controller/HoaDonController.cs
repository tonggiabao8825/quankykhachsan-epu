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
    public class HoaDonController
    {
        public int AddHoaDon(HoaDon hd)
        {
            int mhd = -1;
            string sql = "INSERT INTO Tbl_HoaDon (MAKH, THANHTOAN, TRANGTHAI, NGAYLAPHOADON, GHICHU) OUTPUT INSERTED.MAHOADON VALUES (@mkh,@thanhtoan,@tt,@ngaylap,@ghichu)";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@mkh", hd.MaKH);
                        cmd.Parameters.AddWithValue("@thanhtoan", hd.ThanhToan);
                        cmd.Parameters.AddWithValue("@tt", hd.TrangThai);
                        cmd.Parameters.AddWithValue("@ngaylap", hd.NgayLapHoaDon);
                        cmd.Parameters.AddWithValue("@ghichu", hd.GhiChu);
                        mhd = (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return mhd;
        }
    }
}
