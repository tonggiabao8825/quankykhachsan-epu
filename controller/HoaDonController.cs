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

        /// <summary>
        /// Cập nhật trạng thái hóa đơn và thời gian thanh toán
        /// </summary>
        public bool UpdateHoaDonCheckout(int maHoaDon)
        {
            string sql = @"UPDATE Tbl_HoaDon 
                            SET TRANGTHAI = 1, 
                                NGAYLAPHOADON = GETDATE() 
                            WHERE MAHOADON = @maHoaDon";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maHoaDon", maHoaDon);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hóa đơn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Lấy thông tin hóa đơn theo mã
        /// </summary>
        public HoaDon GetHoaDonById(int maHoaDon)
        {
            string sql = "SELECT * FROM Tbl_HoaDon WHERE MAHOADON = @maHoaDon";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maHoaDon", maHoaDon);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new HoaDon
                                {
                                    MaHoaDon = reader.GetInt32(0),
                                    MaKH = reader.GetInt32(1),
                                    ThanhToan = reader.GetInt32(2),
                                    TrangThai = reader.GetInt32(3),
                                    NgayLapHoaDon = reader.GetDateTime(4),
                                    GhiChu = reader.IsDBNull(5) ? null : reader.GetString(5)
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thông tin hóa đơn: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return null;
        }
    }
}
