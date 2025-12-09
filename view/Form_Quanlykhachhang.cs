using QuanLyKhachSan_Tung.controller;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.view
{
    public partial class Form_Quanlykhachhang : Form
    {
        private KhachHangController khController = new KhachHangController();
        private List<KhachHang> danhSachHienTai;
        public Form_Quanlykhachhang()
        {
            InitializeComponent();

            LoadDanhSachKhachHang();
        }

        private void LoadDanhSachKhachHang()
        {
            danhSachHienTai = khController.GetAllKhachHang();
            HienThiLenListView(danhSachHienTai);
        }
        // Hiển thị List<KhachHang> lên ListView
        private void HienThiLenListView(List<KhachHang> list)
        {
            lsv_khachhang.Items.Clear();
            foreach (var kh in list)
            {
                ListViewItem item = new ListViewItem(kh.MaKH.ToString());
                item.SubItems.Add(kh.TenKH);
                item.SubItems.Add(kh.SoDT);
                item.SubItems.Add(kh.CCCD);
                item.SubItems.Add(kh.Email ?? "");
                item.SubItems.Add(kh.DiaChi ?? "");
                lsv_khachhang.Items.Add(item);
            }
        }
      

        
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "CSV File|*.csv",
                FileName = $"DanhSachKhachHang_{DateTime.Now:yyyyMMdd_HHmm}.csv",
                InitialDirectory = Application.StartupPath
            };


            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(save.FileName, false, System.Text.Encoding.UTF8))
                    {
                        sw.WriteLine("Mã KH,Tên khách hàng,Số điện thoại,CCCD,Email,Địa chỉ");
                        foreach (var kh in danhSachHienTai)
                        {
                            sw.WriteLine($"{kh.MaKH},\"{kh.TenKH}\",\"{kh.SoDT}\",\"{kh.CCCD}\",\"{kh.Email}\",\"{kh.DiaChi}\"");
                        }
                    }
                    MessageBox.Show("Xuất CSV thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(save.FileName) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xuất CSV: " + ex.Message);
                }
            }

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            
        }

        private void pic_csv_MouseEnter(object sender, EventArgs e)
        {
            pic_csv.Cursor = Cursors.Hand;
        }

        private void pic_pdf_MouseEnter(object sender, EventArgs e)
        {
            pic_pdf.Cursor = Cursors.Hand;
        }

        private void pic_lammoi_MouseEnter(object sender, EventArgs e)
        {
            pic_lammoi.Cursor = Cursors.Hand;
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pic_timkiem.Cursor = Cursors.Hand;
        }

        private void pic_locten_MouseEnter(object sender, EventArgs e)
        {
            pic_locten.Cursor = Cursors.Hand;
        }

        private void pic_timkiem_Click(object sender, EventArgs e)
        {
            string cccd = txt_timkiem.Text.Trim();
            if (string.IsNullOrEmpty(cccd))
            {
                LoadDanhSachKhachHang();
                return;
            }

            var ketqua = khController.GetAllKhachHang()
                .FindAll(kh => kh.CCCD.Contains(cccd));

            danhSachHienTai = ketqua;
            HienThiLenListView(ketqua);
        }

        private void pic_locten_Click(object sender, EventArgs e)
        {
            string ten = txt_locten.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(ten))
            {
                LoadDanhSachKhachHang();
                return;
            }

            var ketqua = khController.GetAllKhachHang()
                .FindAll(kh => kh.TenKH.ToLower().Contains(ten));

            danhSachHienTai = ketqua;
            HienThiLenListView(ketqua);
        }

        private void pic_lammoi_Click(object sender, EventArgs e)
        {
            XoaTrangThongTin();
            txt_timkiem.Clear();
            txt_locten.Clear();
            LoadDanhSachKhachHang();
            MessageBox.Show("Đã làm mới dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void lsv_khachhang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsv_khachhang.SelectedItems.Count == 0) return;

            var item = lsv_khachhang.SelectedItems[0];
            txt_ma.Text = item.SubItems[0].Text;
            txt_locten.Text = item.SubItems[1].Text;
            txt_sdt.Text = item.SubItems[2].Text;
            txt_socc.Text = item.SubItems[3].Text;
            txt_email.Text = item.SubItems[4].Text;
            txt_diachi.Text = item.SubItems[5].Text;
        }
        private void XoaTrangThongTin()
        {
            txt_locten.Text = "";
            txt_timkiem.Text = "";
            txt_ma.Text = "";
            txt_sdt.Text = "";
            txt_socc.Text = "";
            txt_email.Text = "";
            txt_diachi.Text = "";

            // Nếu bạn có thêm ô Tên khách hàng thì thêm dòng này:
            // txt_ten.Text = "";
          
        }

        private void Form_Quanlykhachhang_Load(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {
            XoaTrangThongTin();
        }
    }
}
