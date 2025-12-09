using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class HoaDon
    {
        public int MaHoaDon { get; set; }
        public int MaKH { get; set; }
        public int ThanhToan { get; set; }     
        public int TrangThai { get; set; }     
        public DateTime NgayLapHoaDon { get; set; }
        public string GhiChu { get; set; }

        public HoaDon() { }

        public HoaDon(int maHoaDon, int maKH, int thanhToan, int trangThai, DateTime ngayLapHoaDon, string ghiChu = null)
        {
            MaHoaDon = maHoaDon;
            MaKH = maKH;
            ThanhToan = thanhToan;
            TrangThai = trangThai;
            NgayLapHoaDon = ngayLapHoaDon;
            GhiChu = ghiChu;
        }
    }
}
