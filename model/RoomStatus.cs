using System;

namespace QuanLyKhachSan_Tung.model
{
    /// <summary>
    /// Model ??i di?n cho tr?ng thái phòng
    /// </summary>
    public class RoomStatus
    {
        public string MaPhong { get; set; }
        public string TenPhong { get; set; }
        public bool IsOccupied { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime? NgayNhanPhong { get; set; }
        public DateTime? NgayTraPhong { get; set; }

        public RoomStatus()
        {
        }

        public RoomStatus(string maPhong, string tenPhong)
        {
            MaPhong = maPhong;
            TenPhong = tenPhong;
            IsOccupied = false;
        }

        /// <summary>
        /// L?y tr?ng thái phòng d?ng text
        /// </summary>
        public string GetStatusText()
        {
            return IsOccupied ? "?ang có khách" : "S?n sàng";
        }

        /// <summary>
        /// L?y s? ngày ?
        /// </summary>
        public int GetSoNgayO()
        {
            if (NgayNhanPhong.HasValue && NgayTraPhong.HasValue)
            {
                return (NgayTraPhong.Value.Date - NgayNhanPhong.Value.Date).Days;
            }
            return 0;
        }

        /// <summary>
        /// L?y thông tin chi ti?t
        /// </summary>
        public string GetChiTiet()
        {
            if (!IsOccupied || !NgayNhanPhong.HasValue || !NgayTraPhong.HasValue)
                return "";

            DateTime today = DateTime.Today;
            if (today < NgayNhanPhong.Value.Date)
            {
                int soNgay = (NgayNhanPhong.Value.Date - today).Days;
                return $"S?p ??n ({soNgay} ngày n?a)";
            }
            else if (today >= NgayNhanPhong.Value.Date && today < NgayTraPhong.Value.Date)
            {
                int soNgay = (NgayTraPhong.Value.Date - today).Days;
                return $"?ang ? ({soNgay} ngày n?a)";
            }
            else
            {
                return "?ã check-out";
            }
        }
    }
}
