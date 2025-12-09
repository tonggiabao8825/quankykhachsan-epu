using QuanLyKhachSan_Tung.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.view
{
    public partial class Form_zMain : Form
    {
        private Form currentFormChild;
        private Timer _timer = new Timer();
        public Form_zMain()
        {
            InitializeComponent();

            PhanQuyenKhachHang();
        }
        private void customizeButtons(Button btn)
        {
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(0, 0, 0, 0); 
            btn.Height = 50;

            btn.BackColor = Color.FromArgb(72, 93, 114);       
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 85, 120); 

            btn.Click += (sender, e) =>
            {
                ResetAllButtons();

                btn.BackColor = Color.FromArgb(0, 180, 255);   
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 160, 240);
            };
        }
        private void ResetAllButtons()
        {
            var allButtons = new[]
            {
                btn_trangchu, btn_datphong, btn_quanlyphong,
                btn_quanlydatphong, btn_quanlykhachhang,
                btn_quanlydichvu, btn_thoat,btn_dangxuat
            };

            foreach (var b in allButtons)
            {
                b.BackColor = Color.FromArgb(72, 93, 114);
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 85, 120);
            }
        }
        private void openChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pn_body.Controls.Add(childForm);
            pn_body.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void Form_zMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Form_zMain_Load(object sender, EventArgs e)
        {
            openChildForm(new Form_Trangchu());
            ResetAllButtons();                    
            btn_trangchu.BackColor = Color.FromArgb(0, 180, 255);  
            customizeButtons(btn_trangchu);
            customizeButtons(btn_datphong);
            customizeButtons(btn_quanlyphong);
            customizeButtons(btn_quanlydatphong);
            customizeButtons(btn_quanlykhachhang);
            customizeButtons(btn_quanlydichvu);
            customizeButtons(btn_dangxuat);
            customizeButtons(btn_thoat);

            // 1.Hiển thị thông tin người dùng
            HienThiThongTinNguoiDung();


            // Chỉ cần đăng ký một lần, không lặp lại
            _timer.Tick += (object s, EventArgs args) => CapNhatDongHo();
            // 2. Đồng hồ realtime tiếng Việt
            _timer.Interval = 1000;
            _timer.Start();
            CapNhatDongHo();


        }

        private void btn_trangchu_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_Trangchu());

        }

        private void btn_datphong_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_Datphong());
        }

        private void btn_quanlyphong_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_Quanlyphong());
        }

        private void btn_thoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn thoát chương trình không?",
                "Thoát chương trình",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit(); 
            }
            else
            {
            }
        }

        private void Form_zMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thoát chương trình không?",
                    "Xác nhận thoát",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2); 

                if (result == DialogResult.No)
                {
                    e.Cancel = true; 
                    return;
                }
            }
        }

        private void btn_quanlykhachhang_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_Quanlykhachhang());
        }

        private void btn_dangxuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Hide();

                Form_Dangnhap frmLogin = new Form_Dangnhap();
                frmLogin.Show();
            }
        }

        private void btn_quanlydichvu_Click(object sender, EventArgs e)
        {
            openChildForm(new Form_Dichvu());
        }
        private void PhanQuyenKhachHang()
        {
            if (CurrentUser.User == null || CurrentUser.User.Quyen != 1)
                return;

            btn_quanlyphong.Visible = false;
            btn_quanlykhachhang.Visible = false;
            btn_quanlydichvu.Visible = false;
            btn_quanlydatphong.Visible = false;

            btn_trangchu.Visible = true;
            btn_datphong.Visible = true;
            btn_dangxuat.Visible = true;
            btn_thoat.Visible = true;

            var cacNutKhachHang = new List<Button>
            {
                btn_trangchu,
                btn_datphong,
                btn_dangxuat,
                btn_thoat
            };

            var cacNut = new List<Button> { btn_trangchu, btn_datphong, btn_dangxuat, btn_thoat };

            int khoangCach = 30;     
            int yBatDau = 150;       
                                     
            for (int i = 0; i < cacNut.Count; i++)
            {
                var btn = cacNut[i];
                btn.Visible = true;
                btn.Location = new Point(17, yBatDau + i * (btn.Height + khoangCach));
                btn.Width = 199;
            }

            this.Text = $"Moonlight Hotel - Khách hàng: {CurrentUser.User.TenTaiKhoan}";
        }

        private void btnQuanLyDatPhongClick(object sender, EventArgs e)
        {
            openChildForm(new FormQuanLyDatPhong());
        }

        private void HienThiThongTinNguoiDung()
        {
            if (CurrentUser.User == null) return;

            string ten = CurrentUser.User.TenTaiKhoan;
            string vaiTro;
            if (CurrentUser.User.Quyen == 1)
                vaiTro = "KHÁCH HÀNG";
            else if (CurrentUser.User.Quyen == 0)
                vaiTro = "NHÂN VIÊN";
            else
                vaiTro = "QUẢN TRỊ VIÊN";

            this.Text = $"Moonlight Hotel - Xin chào: {ten} ({vaiTro})";

            if (lblWelcome != null)
                lblWelcome.Text = $"Chào mừng, {ten} ({vaiTro})";
        }

        private void CapNhatDongHo()
        {
            var vietnam = new CultureInfo("vi-VN");
            string thu = DateTime.Now.ToString("dddd", vietnam);
            string ngay = DateTime.Now.ToString("dd/MM/yyyy", vietnam);
            string gio = DateTime.Now.ToString("HH:mm:ss");

            if (lblDatetime != null)
                lblDatetime.Text = $"{thu}, {ngay} | {gio}";
        }






    }
}
