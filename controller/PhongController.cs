using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace QuanLyKhachSan_Tung.controller
{
    public class PhongController
    {
        private DBConnect db = new DBConnect();
        public List<Phong> LayTatCaPhong()
        {
            var ds = new List<Phong>();
            string query = "SELECT MAPHONG, TENPHONG, GIAPHONG FROM dbo.Tbl_Phong";
            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while(reader.Read())
                    {
                        var phong = new Phong
                        {
                            MaPhong = reader.GetInt32(0),
                            TenPhong = reader.GetString(1),
                            GiaPhong = reader.GetInt32(2)
                        };
                        ds.Add(phong);
                    }
                }
            }
            return ds;
        }

        public bool ThemPhong(Phong phong)
        {
            string query = "INSERT INTO dbo.Tbl_Phong (TENPHONG, GIAPHONG) VALUES (@TenPhong, @GiaPhong)";
            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenPhong", phong.TenPhong);
                cmd.Parameters.AddWithValue("@GiaPhong", phong.GiaPhong);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public bool XoaPhong(int maPhong)
        {
            string query = "DELETE FROM dbo.Tbl_Phong WHERE MAPHONG = @MaPhong";
            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhong", maPhong);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }
        public bool CapNhatPhong(Phong phong)
        {
            string query = "UPDATE dbo.Tbl_Phong SET TENPHONG = @TenPhong, GIAPHONG = @GiaPhong WHERE MAPHONG = @MaPhong";
            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenPhong", phong.TenPhong);
                cmd.Parameters.AddWithValue("@GiaPhong", phong.GiaPhong);
                cmd.Parameters.AddWithValue("@MaPhong", phong.MaPhong);
                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public List<Phong> LocTheoGia(int giaMin, int giaMax)
        {
            var ds = new List<Phong>();
            string query = "SELECT MAPHONG, TENPHONG, GIAPHONG FROM dbo.Tbl_Phong WHERE GIAPHONG BETWEEN @GiaMin AND @GiaMax";
            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@GiaMin", giaMin);
                cmd.Parameters.AddWithValue("@GiaMax", giaMax);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var phong = new Phong
                        {
                            MaPhong = reader.GetInt32(0),
                            TenPhong = reader.GetString(1),
                            GiaPhong = reader.GetInt32(2)
                        };
                        ds.Add(phong);
                    }
                }
            }
            return ds;
        }

    }
}
