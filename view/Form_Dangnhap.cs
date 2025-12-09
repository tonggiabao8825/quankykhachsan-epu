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
    public partial class Form_Dangnhap : Form
    {
        //khai báo biến
        private TaiKhoanController tkController = new TaiKhoanController();
        private bool isPasswordVisible = false;
        public Form_Dangnhap()
        {
            InitializeComponent();
        }
        private void clearInputFields()
        {
            txt_taikhoan.Clear();
            txt_matkhau.Clear();
        }
        private void linklbl_dangky_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form_Dangky dangky = new Form_Dangky();
            dangky.Show();
            this.Hide();
        }

        private void Form_Dangnhap_Load(object sender, EventArgs e)
        {

        }

        private void btn_truycap_Click(object sender, EventArgs e)
        {
            string taikhoan = txt_taikhoan.Text.Trim();
            string matkhau = txt_matkhau.Text;
            string matkhauMaHoa = new zhelp.Support().EncryptMD5(matkhau);
            // Validate đầu vào
            if (string.IsNullOrEmpty(taikhoan))
            {
                MessageBox.Show("Vui lòng nhập tài khoản!", 
                    "Thông báo",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txt_taikhoan.Focus();
                
                return;
            }

            if (string.IsNullOrEmpty(matkhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", 
                    "Thông báo",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                txt_matkhau.Focus();
                return;
            }

            // Gọi Controller để đăng nhập
            TaiKhoan user = tkController.DangNhap(taikhoan,matkhauMaHoa);

            if (user != null)
            {
                MessageBox.Show($"Chào mừng {taikhoan}!" +
                    $"\nĐăng nhập thành công với quyền: " +
                    (user.Quyen == 0 ? "NHÂN VIÊN" : "KHÁCH HÀNG"),
                    "Thành công", 
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                // Lưu user hiện tại
                CurrentUser.gmail = taikhoan;
                CurrentUser.User = user;
                // Mở form chính
                Form_zMain main = new Form_zMain();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", 
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                clearInputFields();
                txt_taikhoan.Focus();
                txt_taikhoan.SelectAll();
            }
        }

        private void Form_Dangnhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            

        }
        // Click vào icon mắt để hiện/ẩn mật khẩu
        private void pic_show_Click(object sender, EventArgs e)
        {
            isPasswordVisible = !isPasswordVisible; // Đảo trạng thái

            if (isPasswordVisible)
            {
                txt_matkhau.PasswordChar = '\0'; // Hiện mật khẩu
            }
            else
            {
                txt_matkhau.PasswordChar = '*';  // Ẩn mật khẩu
            }
        }

        private void linklbl_quenmk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }
}
