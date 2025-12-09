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
    public class DatPhongController
    {
        public List<Phong> GetPhongTrong(DateTime ngayDen, DateTime ngayDi) 
        {
            List<Phong> listPhongTrong = new List<Phong>();
            string sql = "SELECT * FROM Tbl_Phong WHERE MAPHONG NOT IN " +
                                     "(SELECT DISTINCT MAPHONG FROM Tbl_DatPhong " +
                                     "WHERE NGAYNHANPHONG < @ngayTra AND NGAYTRAPHONG > @ngayNhan)";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn=dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ngayNhan", ngayDen);
                        cmd.Parameters.AddWithValue("@ngayTra", ngayDi);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Phong phong = new Phong();
                                phong.MaPhong = reader.GetInt32(0);
                                phong.TenPhong = reader.GetString(1);
                                phong.GiaPhong = reader.GetInt32(2);
                                listPhongTrong.Add(phong);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return listPhongTrong;
        }

        public bool AddDatPhong(DatPhong datPhong)
        {
            string sql = "INSERT INTO Tbl_DatPhong (MAHOADON, MAPHONG, NGAYNHANPHONG, NGAYTRAPHONG, SONGAYLUUTRU, GIAPHONGHT,TIENPHONGHT) " +
                         "VALUES (@maHoaDon, @maPhong, @ngayNhanPhong, @ngayTraPhong, @soNgayLuuTru, @giaPhongHT,@tienPhongHT)";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@maHoaDon", datPhong.MaHoaDon);
                        cmd.Parameters.AddWithValue("@maPhong", datPhong.MaPhong);
                        cmd.Parameters.AddWithValue("@ngayNhanPhong", datPhong.NgayNhanPhong);
                        cmd.Parameters.AddWithValue("@ngayTraPhong", datPhong.NgayTraPhong);
                        cmd.Parameters.AddWithValue("@soNgayLuuTru", datPhong.SoNgayLuuTru);
                        cmd.Parameters.AddWithValue("@giaPhongHT", datPhong.GiaPhongHT);
                        cmd.Parameters.AddWithValue("@tienPhongHT", datPhong.TienPhongHT);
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

        /// <summary>
        /// Cập nhật thông tin hủy phòng (early checkout)
        /// </summary>
        /// <param name="maHoaDon"></param>
        /// <param name="soNgayOThucTe"></param>
        /// <param name="tienThucTe"></param>
        /// <returns></returns>
        public bool UpdateCancelBooking(int maHoaDon, int soNgayOThucTe, decimal tienThucTe)
        {
            string sqlUpdateDatPhong = @"UPDATE Tbl_DatPhong 
                                          SET SONGAYLUUTRU = @soNgayThucTe,
                                              TIENPHONGHT = @tienThucTe
                                          WHERE MAHOADON = @maHoaDon";

            string sqlUpdateHoaDon = @"UPDATE Tbl_HoaDon 
                                        SET TRANGTHAI = 1,
                                            NGAYLAPHOADON = GETDATE(),
                                            THANHTOAN = @tienThucTe
                                        WHERE MAHOADON = @maHoaDon";

            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Cập nhật bảng DatPhong
                        using (SqlCommand cmd1 = new SqlCommand(sqlUpdateDatPhong, conn, transaction))
                        {
                            cmd1.Parameters.AddWithValue("@soNgayThucTe", soNgayOThucTe);
                            cmd1.Parameters.AddWithValue("@tienThucTe", tienThucTe);
                            cmd1.Parameters.AddWithValue("@maHoaDon", maHoaDon);
                            cmd1.ExecuteNonQuery();
                        }

                        // Cập nhật bảng HoaDon
                        using (SqlCommand cmd2 = new SqlCommand(sqlUpdateHoaDon, conn, transaction))
                        {
                            cmd2.Parameters.AddWithValue("@tienThucTe", tienThucTe);
                            cmd2.Parameters.AddWithValue("@maHoaDon", maHoaDon);
                            cmd2.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Lỗi khi cập nhật hủy phòng: " + ex.Message,
                                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối database: " + ex.Message,
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
