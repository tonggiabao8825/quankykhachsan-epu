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
    }
}
