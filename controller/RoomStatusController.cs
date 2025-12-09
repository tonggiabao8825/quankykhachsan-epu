using QuanLyKhachSan_Tung.database;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.controller
{
    public class RoomStatusController
    {
        private QuanLyDatPhongCtrl _bookingCtrl;

        public RoomStatusController()
        {
            _bookingCtrl = new QuanLyDatPhongCtrl();
        }
        public List<RoomStatus> GetAllRoomStatus()
        {
            List<RoomStatus> roomStatusList = new List<RoomStatus>();

            try
            {
                // L?y t?t c? phòng
                List<string> allRooms = _bookingCtrl.GetAllRoomNumbers();

                // L?y t?t c? booking hi?n t?i
                List<QuanLyDatPhong> currentBookings = _bookingCtrl.GetData();

                foreach (string roomNumber in allRooms)
                {
                    RoomStatus status = new RoomStatus
                    {
                        MaPhong = roomNumber,
                        TenPhong = roomNumber,
                        IsOccupied = false
                    };

                    // Tìm booking cho phòng này
                    var booking = currentBookings.FirstOrDefault(b => b.TenPhong == roomNumber);

                    if (booking != null)
                    {
                        status.IsOccupied = true;
                        status.TenKhachHang = booking.TenKH;
                        status.SoDienThoai = booking.SoDT;
                        status.NgayNhanPhong = booking.NgayNhanPhong;
                        status.NgayTraPhong = booking.NgayTraPhong;
                    }

                    roomStatusList.Add(status);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy trạng thái phòng: " + ex.Message,
                    "L?i", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return roomStatusList;
        }
        public RoomStatus GetRoomStatus(string roomNumber)
        {
            try
            {
                var allStatus = GetAllRoomStatus();
                return allStatus.FirstOrDefault(r => r.TenPhong == roomNumber);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thông tin phòng: " + ex.Message,
       "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }
        public Dictionary<string, int> GetRoomStatistics()
        {
            var stats = new Dictionary<string, int>();

            try
            {
                var allStatus = GetAllRoomStatus();

                stats["TongSoPhong"] = allStatus.Count;
                stats["PhongDangCoKhach"] = allStatus.Count(r => r.IsOccupied);
                stats["PhongTrong"] = allStatus.Count(r => !r.IsOccupied);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thông kê: " + ex.Message,
                           "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return stats;
        }
    }
}
