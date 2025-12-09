using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class QuanLyDatPhong
    {
        public int MaKH { get; set; }
        public string TenKH { get; set; }
        public string Gmail { get; set; }
        public string SoDT { get; set; }
        public string CCCD { get; set; }
        public int MaPhong { get; set; }
        public string TenPhong { get; set; }
        public int GiaPhong { get; set; }
        public int MaHoaDon { get; set; }
        public DateTime NgayNhanPhong { get; set; }
        public DateTime NgayTraPhong { get; set; }
        public string TrangThai { get; set; }

        // Computed properties
        public int SoNgayConLai
        {
            get
            {
                TimeSpan remaining = NgayTraPhong.Date - DateTime.Now.Date;
                return remaining.Days > 0 ? remaining.Days : 0;
            }
        }

        public int SoNgayO
        {
            get
            {
                TimeSpan duration = NgayTraPhong.Date - NgayNhanPhong.Date;
                return duration.Days + 1; // +1 để tính cả ngày check-out
            }
        }

        public decimal TongTien
        {
            get
            {
                return GiaPhong * SoNgayO;
            }
        }

        public QuanLyDatPhong() { }

        public QuanLyDatPhong(int maKH, string tenKH, string gmail, string soDT, string cccd,
          int maPhong, string tenPhong, int giaPhong, int maHoaDon,
             DateTime ngayNhanPhong, DateTime ngayTraPhong, string trangThai)
        {
            MaKH = maKH;
            TenKH = tenKH;
            Gmail = gmail;
            SoDT = soDT;
            CCCD = cccd;
            MaPhong = maPhong;
            TenPhong = tenPhong;
            GiaPhong = giaPhong;
            MaHoaDon = maHoaDon;
            NgayNhanPhong = ngayNhanPhong;
            NgayTraPhong = ngayTraPhong;
            TrangThai = trangThai;
        }
    public decimal TinhTien(int giaPhong, int soNgay, int ngayConLai)
        {
            if (ngayConLai == 0)
            {
                return giaPhong * soNgay;
            }
            if (ngayConLai == 1)
            {
                return giaPhong * soNgay;

            }
            else
            {
                decimal tienPhat = (giaPhong * ngayConLai) * 0.5m;
                return (giaPhong * soNgay) + tienPhat;
            }

        }
    } }

