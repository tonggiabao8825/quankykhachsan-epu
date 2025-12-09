using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.controller
{
    public class TaiKhoanController
    {
        private DBConnect db = new DBConnect(); // Chỉ khởi tạo 1 lần

        // Kiểm tra tài khoản tồn tại
        public bool TonTaiTaiKhoan(string tenTaiKhoan)
        {
            string sql = "SELECT COUNT(*) FROM Tbl_TaiKhoan WHERE TAIKHOAN = @tk";

            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tk", tenTaiKhoan);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        // Đăng ký
        public bool DangKy(string tenTaiKhoan, string matKhau, int quyen)
        {
            if (TonTaiTaiKhoan(tenTaiKhoan)) return false;

            string sql = "INSERT INTO Tbl_TaiKhoan (TAIKHOAN, MATKHAU, QUYEN) VALUES (@tk, @mk, @q)";

            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tk", tenTaiKhoan);
                cmd.Parameters.AddWithValue("@mk", matKhau);
                cmd.Parameters.AddWithValue("@q", quyen);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Đăng nhập
        public TaiKhoan DangNhap(string tenTaiKhoan, string matKhau)
        {
            string sql = "SELECT TAIKHOAN, MATKHAU, QUYEN FROM Tbl_TaiKhoan WHERE TAIKHOAN = @tk AND MATKHAU = @mk";

            using (SqlConnection conn = db.GetConnection())
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@tk", tenTaiKhoan);
                cmd.Parameters.AddWithValue("@mk", matKhau);

                conn.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        return new TaiKhoan
                        {
                            TenTaiKhoan = rdr["TAIKHOAN"].ToString(),
                            MatKhau = rdr["MATKHAU"].ToString(),
                            Quyen = Convert.ToInt32(rdr["QUYEN"])
                        };
                    }
                }
            }
            return null;
        }


    }
}
