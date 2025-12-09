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
    public class KhachHangController
    {
        //lấy tất cả khách hàng
        public List<KhachHang> GetAllKhachHang()
        {
            //Lấy tất cả khách hàng từ database
            List<KhachHang> listKhachHang = new List<KhachHang>();
            String sql = "SELECT * FROM Tbl_KhachHang";
            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                KhachHang khachHang = new KhachHang();
                                khachHang.MaKH = reader.GetInt32(0);
                                khachHang.TenKH = reader.GetString(1);
                                khachHang.SoDT = reader.GetString(2);
                                khachHang.CCCD = reader.GetString(3);
                                khachHang.Email = reader.GetString(4);
                                khachHang.DiaChi = reader.GetString(5);
                                listKhachHang.Add(khachHang);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return listKhachHang;
        }

        //Lấy khách hàng theo mã khách hàng
        public KhachHang GetKhachHangByMaKH(int maKH)
        {
            KhachHang khachHang = null;
            String sql = "SELECT * FROM Tbl_KhachHang WHERE MaKH = @MaKH";
            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                khachHang = new KhachHang();
                                khachHang.MaKH = reader.GetInt32(0);
                                khachHang.TenKH = reader.GetString(1);
                                khachHang.SoDT = reader.GetString(2);
                                khachHang.CCCD = reader.GetString(3);
                                khachHang.Email = reader.GetString(4);
                                khachHang.DiaChi = reader.GetString(5);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            return khachHang;
        }

        //Lấy thông tin khách hàng theo Gmail
        public KhachHang GetKhachHangByEmail(string email)
        {
            KhachHang khachHang = null;
            String sql = "SELECT * FROM Tbl_KhachHang WHERE Email = @Email";
            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                khachHang = new KhachHang();
                                khachHang.MaKH = reader.GetInt32(0);
                                khachHang.TenKH = reader.GetString(1);
                                khachHang.SoDT = reader.GetString(2);
                                khachHang.CCCD = reader.GetString(3);
                                khachHang.Email = reader.GetString(4);
                                khachHang.DiaChi = reader.GetString(5);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return khachHang;
        }

        //thêm khách hàng trả về mã khách hàng
        public int AddKhachHang(KhachHang khachHang)
        {
            int maKH = -1;
            String sql = "INSERT INTO Tbl_KhachHang (TenKH, SoDT, CCCD, Email, DiaChi) " +
                         "OUTPUT INSERTED.MaKH " +
                         "VALUES (@TenKH, @SoDT, @CCCD, @Email, @DiaChi)";
            try
            {
                DBConnect dbConnect = new DBConnect();
                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenKH", khachHang.TenKH);
                        cmd.Parameters.AddWithValue("@SoDT", khachHang.SoDT);
                        cmd.Parameters.AddWithValue("@CCCD", khachHang.CCCD);
                        cmd.Parameters.AddWithValue("@Email", khachHang.Email);
                        cmd.Parameters.AddWithValue("@DiaChi", khachHang.DiaChi);
                        maKH = (int)cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return maKH;
        }

        public KhachHang GetKhachHangByCCCD(string cccd)
        {
            KhachHang khachHang = null;
            string sql = "SELECT MAKH, TENKH, SODT, CCCD, EMAIL, DIACHI " +
                "FROM Tbl_KhachHang " +
                "WHERE CCCD = @CCCD";

            try
            {
                DBConnect dbConnect = new DBConnect();

                using (SqlConnection conn = dbConnect.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@CCCD", cccd.Trim());

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                khachHang = new KhachHang
                                {
                                    MaKH = reader.GetInt32(reader.GetOrdinal("MAKH")),
                                    TenKH = reader.GetString(reader.GetOrdinal("TENKH")),
                                    SoDT = reader.GetString(reader.GetOrdinal("SODT")),
                                    CCCD = reader.GetString(reader.GetOrdinal("CCCD")),
                                    Email = reader.IsDBNull(reader.GetOrdinal("EMAIL"))
                                           ? ""
                                           : reader.GetString(reader.GetOrdinal("EMAIL")),
                                    DiaChi = reader.IsDBNull(reader.GetOrdinal("DIACHI"))
                                           ? ""
                                           : reader.GetString(reader.GetOrdinal("DIACHI"))
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm khách hàng theo CCCD:\n" + ex.Message,
                                "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return khachHang;
        }


    }
}
