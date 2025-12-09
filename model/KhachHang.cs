using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class KhachHang
    {
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public string SoDT { get; set; }
        public string CCCD { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }

        public KhachHang() { }

        public KhachHang(int maKH, string tenKH, string soDT, string cccd, string email, string diaChi)
        {
            MaKH = maKH;
            TenKH = tenKH;
            SoDT = soDT;
            CCCD = cccd;
            Email = email;
            DiaChi = diaChi;
        }
    }
}
