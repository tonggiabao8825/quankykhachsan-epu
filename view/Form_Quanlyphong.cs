using QuanLyKhachSan_Tung.controller;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.view
{
    public partial class Form_Quanlyphong : Form
    {
        private PhongController phongController = new PhongController();
        private List<Phong> dsPhong; // lưu toàn bộ dữ liệu để lọc
        public Form_Quanlyphong()
        {
            InitializeComponent();

            LoadDuLieuPhong();
            cbo_locgia.SelectedIndex = 0;
        }

        // Load toàn bộ phòng vào ListView
        private void LoadDuLieuPhong()
        {
            lsv_phong.Items.Clear();
            dsPhong = phongController.LayTatCaPhong();

            foreach (var p in dsPhong)
            {
                ListViewItem item = new ListViewItem(p.MaPhong.ToString());
                item.SubItems.Add(p.TenPhong);
                item.SubItems.Add(p.GiaPhong.ToString("N0") + " VNĐ");
                item.Tag = p;
                lsv_phong.Items.Add(item);
            }
        }
        // Hiển thị phòng đã lọc
        private void HienThiDanhSachPhong(List<Phong> list)
        {
            lsv_phong.Items.Clear();
            foreach (var p in list)
            {
                ListViewItem item = new ListViewItem(p.MaPhong.ToString());
                item.SubItems.Add(p.TenPhong);
                item.SubItems.Add(p.GiaPhong.ToString("N0") + " VNĐ");
                item.Tag = p;
                lsv_phong.Items.Add(item);
            }
        }
        private void Form_Quanlyphong_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void Form_Quanlyphong_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Phong p = new Phong
            {
                TenPhong = txt_ten.Text.Trim(),
                GiaPhong = int.Parse(txt_gia.Text.Replace(",", ""))
            };

            if (phongController.ThemPhong(p))
            {
                MessageBox.Show("Thêm phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuLieuPhong(); // làm mới danh sách
                LamMoiForm();
            }
            else
            {
                MessageBox.Show("Thêm phòng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void cbo_locgia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dsPhong == null) return;

            string selected = cbo_locgia.SelectedItem.ToString();

            List<Phong> ketQua;

            switch (selected)
            {
                case "Tất cả":
                    ketQua = dsPhong;
                    break;
                case "Dưới 300,000 VNĐ":
                    ketQua = dsPhong.Where(p => p.GiaPhong < 300000).ToList();
                    break;
                case "300,000 VNĐ - 600,000 VNĐ":
                    ketQua = dsPhong.Where(p => p.GiaPhong >= 300000 && p.GiaPhong <= 600000).ToList();
                    break;
                case "Trên 600,000 VNĐ":
                    ketQua = dsPhong.Where(p => p.GiaPhong > 600000).ToList();
                    break;
                default:
                    ketQua = dsPhong;
                    break;
            }

            HienThiDanhSachPhong(ketQua);
        }

        private void lsv_phong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsv_phong.SelectedItems.Count > 0)
            {
                ListViewItem item = lsv_phong.SelectedItems[0];
                Phong p = (Phong)item.Tag;

                txt_ma.Text = p.MaPhong.ToString();
                txt_ten.Text = p.TenPhong;
                txt_gia.Text = p.GiaPhong.ToString();
            }
        }
        // Validate dữ liệu nhập
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txt_ten.Text))
            {
                MessageBox.Show("Vui lòng nhập tên phòng!", 
                    "Thông báo", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txt_ten.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txt_gia.Text))
            {
                MessageBox.Show("Vui lòng nhập giá phòng!", 
                    "Thông báo", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txt_gia.Focus();
                return false;
            }

            if (!int.TryParse(txt_gia.Text.Replace(",", ""), out int gia) || gia <= 0)
            {
                MessageBox.Show("Giá phòng phải là số nguyên dương!", 
                    "Lỗi định dạng", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txt_gia.Focus();
                txt_gia.SelectAll();
                return false;
            }

            return true;
        }

        private void btn_sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ma.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            Phong p = new Phong
            {
                MaPhong = int.Parse(txt_ma.Text),
                TenPhong = txt_ten.Text.Trim(),
                GiaPhong = int.Parse(txt_gia.Text.Replace(",", ""))
            };

            if (phongController.CapNhatPhong(p))
            {
                MessageBox.Show("Cập nhật phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDuLieuPhong();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



        }

        private void btn_xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ma.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phòng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int maPhong = int.Parse(txt_ma.Text);
                if (phongController.XoaPhong(maPhong))
                {
                    MessageBox.Show("Xóa phòng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieuPhong();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại! Có thể phòng đang được sử dụng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

         // Làm mới các ô nhập liệu
        private void LamMoiForm()
        {
            txt_ma.Clear();
            txt_ten.Clear();
            txt_gia.Clear();
            txt_ten.Focus();
            lsv_phong.SelectedItems.Clear();
        }

        private void Form_Quanlyphong_MouseClick(object sender, MouseEventArgs e)
        {
            LamMoiForm();
        }
    }
}
