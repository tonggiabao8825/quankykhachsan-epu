using QuanLyKhachSan_Tung.controller;
using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.view
{
    public partial class Form_Datphong : Form
    {
        private Form currentFormChild;
        private DatPhongController ctrDP = new DatPhongController();
        private PhongController ctrP = new PhongController();
        private KhachHangController ctrKH = new KhachHangController();
        private DatPhong dp = new DatPhong();
        private KhachHang kh = new KhachHang();
        private Phong p = new Phong();
        public Form_Datphong()
        {
            InitializeComponent();
        }
        private void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panel_body.Controls.Add(childForm);
            panel_body.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btn_timkiem_Click(object sender, EventArgs e)
        {
            if(lsv_dsphong.SelectedItems.Count<=0)
            {
                MessageBox.Show("Vui lòng chọn phòng để đặt!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                p.MaPhong = int.Parse(lsv_dsphong.SelectedItems[0].SubItems[0].Text);
                p.TenPhong = lsv_dsphong.SelectedItems[0].SubItems[1].Text;
                p.GiaPhong = int.Parse(lsv_dsphong.SelectedItems[0].SubItems[5].Text.Replace("VND / đêm","").Replace(".",""));
                dp.MaHoaDon = 0;
                dp.MaPhong= p.MaPhong;
                dp.NgayNhanPhong = dtp_ngayden.Value;
                dp.NgayTraPhong = dtp_ngaydi.Value;
                dp.GiaPhongHT= p.GiaPhong;
                dp.SoNgayLuuTru= (dp.NgayTraPhong - dp.NgayNhanPhong).Days+1;
                dp.TienPhongHT= dp.SoNgayLuuTru* dp.GiaPhongHT;
                OpenChildForm(new Form_timkiem(p,dp));
            }
        }

        private void Form_Datphong_Load(object sender, EventArgs e)
        {
            lsv_dsphong.Font = new Font("Arial", 12, FontStyle.Regular);
        }

        private void dtp_ngayden_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btn_timkiem_Click_1(object sender, EventArgs e)
        {
            DateTime ngayDen = dtp_ngayden.Value;
            DateTime ngayDi = dtp_ngaydi.Value;
            if(ngayDi<=ngayDen)
            {
                MessageBox.Show("Ngày đến và ngày đi không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            List<Phong> dsPhong = ctrDP.GetPhongTrong(ngayDen, ngayDi);
            if (dsPhong.Count == 0)
            {
                MessageBox.Show("Không có phòng trống trong khoảng thời gian này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            lsv_dsphong.Items.Clear();
            foreach (Phong p in dsPhong)
            {
                ListViewItem item = new ListViewItem(p.MaPhong.ToString());
                item.SubItems.Add(p.TenPhong);
                item.SubItems.Add("Phòng đôi");
                item.SubItems.Add("2 người");
                item.SubItems.Add("Tivi, Wifi, Bồn tắm, Ban công");
                item.SubItems.Add(HienThiTien(p.GiaPhong)+"VND / đêm");
                lsv_dsphong.Items.Add(item);

            }
        }
        public string HienThiTien(int gia)
        {
            string luuu = gia.ToString();
            StringBuilder kq=new StringBuilder();
            int count = 0;
            for(int i=luuu.Length-1;i>=0;i--)
            {
                kq.Insert(0, luuu[i]);
                count++;
                if(count==3 && i!=0)
                {
                    kq.Insert(0, '.');
                    count = 0;
                }
            }
            return kq.ToString();
        }

        private void btn_lammoi_Click(object sender, EventArgs e)
        {
            lsv_dsphong.Items.Clear();
        }

        private void lsv_dsphong_MouseClick(object sender, MouseEventArgs e)
        {

        }

        private void btn_chitiet_Click(object sender, EventArgs e)
        {

        }
    }
}
