using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public  class TaiKhoan
    {
        public string TenTaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public int Quyen { get; set; } 

        public TaiKhoan() { }

        public TaiKhoan(string tenTaiKhoan, string matKhau, int quyen)
        {
            TenTaiKhoan = tenTaiKhoan;
            MatKhau = matKhau;
            Quyen = quyen;
        }
    }
}
