using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    internal class ChiTietDichVu
    {

        public int MaHoaDon { get; set; }
        public int MaDichVu { get; set; }
        public int GiaDichVuHT { get; set; }   // Giá dịch vụ tại thời điểm sử dụng

        public ChiTietDichVu() { }

        public ChiTietDichVu(int maHoaDon, int maDichVu, int giaDichVuHT)
        {
            MaHoaDon = maHoaDon;
            MaDichVu = maDichVu;
            GiaDichVuHT = giaDichVuHT;
        }

    }
}
