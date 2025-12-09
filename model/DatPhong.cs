using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class DatPhong
    {
        public int MaHoaDon { get; set; }
        public int MaPhong { get; set; }
        public DateTime NgayNhanPhong { get; set; }
        public DateTime NgayTraPhong { get; set; }
        public int SoNgayLuuTru { get; set; }
        public int GiaPhongHT { get; set; }    // Giá phòng hiện tại khi đặt
        public int TienPhongHT { get; set; }   // Thành tiền phòng

        public DatPhong() { }

        public DatPhong(int maHoaDon, int maPhong, DateTime ngayNhanPhong, DateTime ngayTraPhong,
                        int soNgayLuuTru, int giaPhongHT, int tienPhongHT)
        {
            MaHoaDon = maHoaDon;
            MaPhong = maPhong;
            NgayNhanPhong = ngayNhanPhong;
            NgayTraPhong = ngayTraPhong;
            SoNgayLuuTru = soNgayLuuTru;
            GiaPhongHT = giaPhongHT;
            TienPhongHT = tienPhongHT;
        }
    }
}
