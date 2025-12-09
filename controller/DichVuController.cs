using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.controller
{
    public class DichVuController
    {
        private DBConnect db=new DBConnect();
        public List<DichVu> GetAllDichVu()
        {
            List<DichVu> listDV = new List<DichVu>();
            string sql = "SELECT * FROM Tbl_DichVu";
            try
            {
                DBConnect dBConnect = new DBConnect();
                using (SqlConnection conn = dBConnect.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        DichVu dv = new DichVu();
                        dv.MaDichVu = reader.GetInt32(0);
                        dv.TenDichVu = reader.GetString(1);
                        dv.GiaDichVu = reader.GetInt32(2);
                        listDV.Add(dv);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            return listDV;
        }

        public int InsertDichVu(string ten, decimal gia)
        {
            string query = @"
            INSERT INTO Tbl_DichVu (TENDICHVU, GIADICHVU)
            VALUES (@ten, @gia);
            SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ten", ten);
                    cmd.Parameters.AddWithValue("@gia", Convert.ToInt32(gia));

                    object result = cmd.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int newId))
                    {
                        return newId;
                    }
                }
            }

            return -1;
        }

        public bool Update(int ma, string ten, int gia)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();

                string sql = @"
            UPDATE Tbl_DichVu
            SET 
                TENDICHVU = @ten,
                GIADICHVU = @gia
            WHERE MADICHVU = @ma";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@ten", SqlDbType.VarChar, 100).Value = ten;
                    cmd.Parameters.Add("@gia", SqlDbType.Int).Value = gia;
                    cmd.Parameters.Add("@ma", SqlDbType.Int).Value = ma;

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        public bool Delete(int ma)
        {
            using (SqlConnection conn = db.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Tbl_DichVu WHERE MADICHVU = @ma";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@ma", ma);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public DataTable GetAllDataTable()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT MADICHVU AS MaDV, TENDICHVU AS TenDV, GIADICHVU AS Gia FROM Tbl_DichVu";
            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable TimKiemTatCaCot(string keyword)
        {
            DataTable dt = new DataTable();
            string sql = @"
                    SELECT MADICHVU AS MaDV, TENDICHVU AS TenDV, GIADICHVU AS Gia
                    FROM Tbl_DichVu
                    WHERE CAST(MADICHVU AS NVARCHAR) LIKE @keyword
                       OR TENDICHVU LIKE @keyword
                       OR CAST(GIADICHVU AS NVARCHAR) LIKE @keyword";

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                da.Fill(dt);
            }
            return dt;
        }

        public DataTable TimKiemTheoPhanKhucGia(string giaSegment)
        {
            string sql = @"
                SELECT MADICHVU AS MaDV, TENDICHVU AS TenDV, GIADICHVU AS Gia
                FROM Tbl_DichVu
                WHERE 1 = 1
            ";

            if (giaSegment == "low")
                sql += " AND GIADICHVU < 100000";
            else if (giaSegment == "medium")
                sql += " AND GIADICHVU BETWEEN 100000 AND 300000";
            else if (giaSegment == "high")
                sql += " AND GIADICHVU > 300000";

            DataTable dt = new DataTable();

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }

        public bool IsTenDichVuExists(string ten)
        {
            string sql = "SELECT COUNT(*) FROM Tbl_DichVu WHERE TENDICHVU = @ten";

            using (SqlConnection conn = db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.Parameters.AddWithValue("@ten", ten);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }
    }
}
