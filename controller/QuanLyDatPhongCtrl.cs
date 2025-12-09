using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.controller
{
    public class QuanLyDatPhongCtrl
    {
        // Biến static lưu tạm các phòng vừa checkout
        public static List<string> PhongVuaTra = new List<string>();

        // Func này để lấy dữ liệu đặt phòng từ hôm nay trở đi
        public List<QuanLyDatPhong> GetData()
        {
            List<QuanLyDatPhong> data = new List<QuanLyDatPhong>();

            string sqlPrompt = @"SELECT KH.MAKH, KH.TENKH, KH.EMAIL, KH.SODT, KH.CCCD, 
                                P.MAPHONG, P.TENPHONG, P.GIAPHONG,
                                HD.MAHOADON,
                                DP.NGAYNHANPHONG, DP.NGAYTRAPHONG 
                                FROM Tbl_KhachHang KH 
                                JOIN Tbl_HoaDon HD ON KH.MAKH = HD.MAKH 
                                JOIN Tbl_DatPhong DP ON HD.MAHOADON = DP.MAHOADON 
                                JOIN Tbl_Phong P ON DP.MAPHONG = P.MAPHONG 
                                WHERE DP.NGAYTRAPHONG >= GETDATE() 
                                AND HD.TRANGTHAI = 0
                                ORDER BY DP.NGAYNHANPHONG ASC";

            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sqlPrompt, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        QuanLyDatPhong item = new QuanLyDatPhong
                        {
                            MaKH = Convert.ToInt32(reader["MAKH"]),
                            TenKH = reader["TENKH"].ToString(),
                            Gmail = reader["EMAIL"].ToString(),
                            SoDT = reader["SODT"].ToString(),
                            CCCD = reader["CCCD"].ToString(),
                            MaPhong = Convert.ToInt32(reader["MAPHONG"]),
                            TenPhong = reader["TENPHONG"].ToString(),
                            GiaPhong = Convert.ToInt32(reader["GIAPHONG"]),
                            MaHoaDon = Convert.ToInt32(reader["MAHOADON"]),
                            NgayNhanPhong = Convert.ToDateTime(reader["NGAYNHANPHONG"]),
                            NgayTraPhong = Convert.ToDateTime(reader["NGAYTRAPHONG"])
                        };
                        data.Add(item);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu đặt phòng: " + ex.Message,
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return data;
        }

        // Func này lấy dữ liệu đặt phòng theo range date, logic lúc đầu là lọc theo từng tuần nhưng đã đổi thì design dạng calender view quá khó @@
        public List<QuanLyDatPhong> GetData(DateTime startDate, DateTime endDate)
        {
            List<QuanLyDatPhong> data = new List<QuanLyDatPhong>();

            string sqlPrompt = @"SELECT KH.MAKH, KH.TENKH, KH.EMAIL, KH.SODT, KH.CCCD, 
                                P.MAPHONG, P.TENPHONG, P.GIAPHONG,
                                HD.MAHOADON,
                                DP.NGAYNHANPHONG, DP.NGAYTRAPHONG 
                                FROM Tbl_KhachHang KH 
                                JOIN Tbl_HoaDon HD ON KH.MAKH = HD.MAKH 
                                JOIN Tbl_DatPhong DP ON HD.MAHOADON = DP.MAHOADON 
                                JOIN Tbl_Phong P ON DP.MAPHONG = P.MAPHONG 
                                WHERE DP.NGAYTRAPHONG >= @StartDate 
                                AND DP.NGAYNHANPHONG <= @EndDate
                                ORDER BY P.TENPHONG, DP.NGAYNHANPHONG ASC";

            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sqlPrompt, conn);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        QuanLyDatPhong item = new QuanLyDatPhong
                        {
                            MaKH = Convert.ToInt32(reader["MAKH"]),
                            TenKH = reader["TENKH"].ToString(),
                            Gmail = reader["EMAIL"].ToString(),
                            SoDT = reader["SODT"].ToString(),
                            CCCD = reader["CCCD"].ToString(),
                            MaPhong = Convert.ToInt32(reader["MAPHONG"]),
                            TenPhong = reader["TENPHONG"].ToString(),
                            GiaPhong = Convert.ToInt32(reader["GIAPHONG"]),
                            MaHoaDon = Convert.ToInt32(reader["MAHOADON"]),
                            NgayNhanPhong = Convert.ToDateTime(reader["NGAYNHANPHONG"]),
                            NgayTraPhong = Convert.ToDateTime(reader["NGAYTRAPHONG"])
                        };
                        data.Add(item);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy dữ liệu đặt phòng theo tuần: " + ex.Message,
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return data;
        }

        // Func này lấy tất cả dữ liệu đặt phòng 
        public List<QuanLyDatPhong> getAllData()
        {
            List<QuanLyDatPhong> data = new List<QuanLyDatPhong>();

            string sqlPrompt = @"SELECT KH.MAKH, KH.TENKH, KH.EMAIL, KH.SODT, KH.CCCD, 
                                P.MAPHONG, P.TENPHONG, P.GIAPHONG,
                                HD.MAHOADON,
                                DP.NGAYNHANPHONG, DP.NGAYTRAPHONG 
                                FROM Tbl_KhachHang KH 
                                JOIN Tbl_HoaDon HD ON KH.MAKH = HD.MAKH 
                                JOIN Tbl_DatPhong DP ON HD.MAHOADON = DP.MAHOADON 
                                JOIN Tbl_Phong P ON DP.MAPHONG = P.MAPHONG 
                                ORDER BY DP.NGAYNHANPHONG ASC";

            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sqlPrompt, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        QuanLyDatPhong item = new QuanLyDatPhong
                        {
                            MaKH = Convert.ToInt32(reader["MAKH"]),
                            TenKH = reader["TENKH"].ToString(),
                            Gmail = reader["EMAIL"].ToString(),
                            SoDT = reader["SODT"].ToString(),
                            CCCD = reader["CCCD"].ToString(),
                            MaPhong = Convert.ToInt32(reader["MAPHONG"]),
                            TenPhong = reader["TENPHONG"].ToString(),
                            GiaPhong = Convert.ToInt32(reader["GIAPHONG"]),
                            MaHoaDon = Convert.ToInt32(reader["MAHOADON"]),
                            NgayNhanPhong = Convert.ToDateTime(reader["NGAYNHANPHONG"]),
                            NgayTraPhong = Convert.ToDateTime(reader["NGAYTRAPHONG"])
                        };
                        data.Add(item);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc dữ liệu: " + ex.Message,
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return data;
        }

        public List<string> GetAllRoomNumbers()
        {
            List<string> roomNumbers = new List<string>();

            string sqlPrompt = "SELECT TENPHONG FROM Tbl_Phong ORDER BY TENPHONG ASC";

            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sqlPrompt, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        roomNumbers.Add(reader["TENPHONG"].ToString());
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy danh sách phòng: " + ex.Message,
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return roomNumbers;
        }

        // Func này lấy danh sách phòng vừa checkout (đang trong trạng thái dọn dẹp)
        // Điều kiện: TrangThai = 1 và (thời gian hiện tại - thời gian lập hóa đơn) < 5 tiếng
        public List<string> GetPhongVuaCheckout()
        {
            List<string> phongVuaTra = new List<string>();

                        string sqlPrompt = @"SELECT DISTINCT P.TENPHONG
                                                FROM Tbl_Phong P
                                                JOIN Tbl_DatPhong DP ON P.MAPHONG = DP.MAPHONG
                                                JOIN Tbl_HoaDon HD ON DP.MAHOADON = HD.MAHOADON
                                                WHERE HD.TRANGTHAI = 1 
                                                AND DATEDIFF(HOUR, HD.NGAYLAPHOADON, GETDATE()) < 5
                                                ORDER BY P.TENPHONG ASC";

            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sqlPrompt, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        phongVuaTra.Add(reader["TENPHONG"].ToString());
                    }

                    reader.Close();
                }

                // Cập nhật biến static
                PhongVuaTra = phongVuaTra;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy danh sách phòng vừa checkout: " + ex.Message,
                               "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return phongVuaTra;
        }
    }
}

