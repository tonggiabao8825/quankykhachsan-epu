using QuanLyKhachSan_Tung.controller;
using QuanLyKhachSan_Tung.model;
using QuanLyKhachSan_Tung.zhelp;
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
    public partial class Form_Dangky : Form
    {
        private TaiKhoanController tkController = new TaiKhoanController();
        private Support support = new Support(); 
        private bool isPasswordVisible = false;
        public Form_Dangky()
        {
            InitializeComponent();

            this.Load += Form_Dangky_Load;
            
        }
        private void clearInputFields()
        {
            txt_taikhoan.Clear();
            txt_matkhau.Clear();
            txt_nhaplaimk.Clear();
        }
        private void Form_Dangky_Load(object sender, EventArgs e)
        {
            txt_matkhau.PasswordChar = '*';
            txt_nhaplaimk.PasswordChar = '*';
           
        }
        
        private void PictureBox2_Click(object sender, EventArgs e)
        {
            
        }
        private void linklbl_dangnhap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            Form_Dangnhap dangnhap = new Form_Dangnhap();
            dangnhap.Show();
            this.Hide();
        }
        private void btn_xacthuc_Click(object sender, EventArgs e)
        {
            string taikhoan = txt_taikhoan.Text.Trim();
            string matkhau = txt_matkhau.Text;
            string nhaplaimk = txt_nhaplaimk.Text;

            // Validate
            if (string.IsNullOrEmpty(taikhoan) || string.IsNullOrEmpty(matkhau) || string.IsNullOrEmpty(nhaplaimk))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", 
                    "Thông báo",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
                return;
            }

            //check email hợp lệ
            if (!support.IsValidGmail(taikhoan))
            {
                MessageBox.Show("Tài khoản phải là Gmail hợp lệ!" 
                    +"\nVí dụ: abc123@gmail.com", 
                    "Email sai",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                clearInputFields();
                txt_taikhoan.Focus();
                return;
            }
            //check mật khẩu nhập lại
            if (matkhau != nhaplaimk)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp!", 
                    "Lỗi", MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txt_matkhau.Clear();
                txt_nhaplaimk.Clear();
                txt_nhaplaimk.SelectAll();
                txt_nhaplaimk.Focus();
                return;
            }
            // Kiểm tra mật khẩu mạnh 
            if (!support.IsStrongPassword(matkhau))
            {
                MessageBox.Show(
                    "Mật khẩu chưa đủ mạnh!\n\nYêu cầu:\n" +
                    "• Tối thiểu 6 ký tự\n" +
                    "• Có ít nhất 1 chữ hoa (A-Z)\n" +
                    "• Có ít nhất 1 chữ thường (a-z)\n" +
                    "• Có ít nhất 1 ký tự đặc biệt: ! @ # $ % ^ & *",
                    "Mật khẩu yếu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txt_matkhau.Clear();
                txt_nhaplaimk.Clear();
                txt_matkhau.Focus();
                txt_matkhau.SelectAll();
                return;
            }
            //check tai khoan da ton tai
            if (tkController.TonTaiTaiKhoan(taikhoan))
            {
                MessageBox.Show("Email này đã được đăng ký!\nVui lòng dùng Gmail khác.", 
                    "Trùng tài khoản",
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Stop);
                clearInputFields();
                return;
            }

            // Mã hóa mật khẩu trc khi lưu database EncryptMD5 
            string matkhauDaMaHoa = support.EncryptMD5(matkhau);

            bool dangkyThanhCong = tkController.DangKy(taikhoan, matkhauDaMaHoa, 1);

            if (dangkyThanhCong)
            {
                DialogResult result = MessageBox.Show(
                    "Đăng ký thành công!\n\nBạn muốn đăng nhập luôn không?",
                    "Thành công!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    
                    Form_Dangnhap dangnhap = new Form_Dangnhap();
                    dangnhap.Show(); // Mở form đăng nhập
                    this.Hide(); // Ẩn form đăng ký
                }
                else
                {
                    MessageBox.Show("Bạn có thể đăng nhập bất kỳ lúc nào bằng tài khoản vừa tạo!",
                        "Hoàn tất",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Đăng ký thất bại! Vui lòng thử lại sau.", 
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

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

        private void Form_Dangky_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void Form_Dangky_Load_1(object sender, EventArgs e)
        {
            
        }
        
    }
}
