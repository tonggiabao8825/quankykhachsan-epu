using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class Phong
    {
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int GiaPhong { get; set; }

        public Phong() { }

        public Phong(int maPhong, string tenPhong, int giaPhong)
        {
            MaPhong = maPhong;
            TenPhong = tenPhong;
            GiaPhong = giaPhong;
        }

    }
}
