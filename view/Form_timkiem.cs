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
    public partial class Form_timkiem : Form
    {
        private List<DichVu> listDV = new List<DichVu>();
        private KhachHang kh =null;
        private HoaDon hd=new HoaDon();
        private DatPhong datp = new DatPhong();
        private KhachHangController ctrKH=new KhachHangController();
        private DichVuController ctrDV=new DichVuController();
        private HoaDonController ctrHd=new HoaDonController();
        private DatPhongController ctrDp=new DatPhongController();
        private ChiTietDichVuController ctrCt=new ChiTietDichVuController();
        private int tienDV = 0;
        private int tienPhong = 0;
        private int tienThanhToan = 0;
        public Form_timkiem(Phong p,DatPhong dp)
        {

            InitializeComponent();
            dienThongTin( p, dp);
            setNULL();
            setEnablePhong(false);
            setEnableKH(false);
            listDV= ctrDV.GetAllDichVu();
            lb_dichvu.DataSource = listDV;
            tienPhong = p.GiaPhong * dp.SoNgayLuuTru;
            tb_tienphong.Text = HienThiTien(tienPhong);
            tienThanhToan = tienPhong;
            tb_thanhtoan.Text = HienThiTien(tienThanhToan);
            datp= dp;
            //checkTTKH();

        }
        public Form_timkiem()
        {
            InitializeComponent();
        }
        public void checkTTKH()
        {
            string gmail = tb_gmail.Text;
            if(gmail=="")
            {
                MessageBox.Show("Vui lòng nhập gmail để kiểm tra thông tin khách hàng!");
                setNULL();
                setEnableKH(false);
                return;
            }
            if (gmail != CurrentUser.gmail)
            {
                MessageBox.Show("Gmail không đúng với gmail đã đăng nhập!");
                setNULL();
                setEnableKH(false);
                return;
            }
            kh=ctrKH.GetKhachHangByEmail(gmail);
            if (kh == null)
            {
                setEnableKH(true);
                setNULL();
                return;
            }
            tb_tenkh.Text = kh.TenKH;
            tb_cccd.Text = kh.CCCD;
            tb_sdt.Text = kh.SoDT;
            tb_diachi.Text = kh.DiaChi;
        }
        public void setNULL()
        {
            tb_tenkh.Text = "";
            tb_cccd.Text = "";
            tb_sdt.Text = "";
            tb_diachi.Text = "";
            //tb_gmail.Text = "";
            //tb_maphong.Text = "";
            //tb_tenphong.Text = "";
            //tb_giaphong.Text = "";
            //tb_snluutru.Text = "";
            //dtp_ngayden.Value = DateTime.Now;
            //dtp_ngaydi.Value = DateTime.Now;
        }
        public void setEnableKH(bool t)
        {
            tb_tenkh.Enabled = t;
            tb_cccd.Enabled = t;
            tb_sdt.Enabled = t;
            tb_diachi.Enabled = t;
        }
        public void setEnablePhong(bool t)
        {
            tb_maphong.Enabled = t;
            tb_tenphong.Enabled = t;
            dtp_ngayden.Enabled = t;
            dtp_ngaydi.Enabled = t;
            tb_giaphong.Enabled = t;
            tb_snluutru.Enabled = t;
            tb_tienphong.Enabled = t;
            tb_tiendv.Enabled = t;
            tb_thanhtoan.Enabled = t;
        }
        public void dienThongTin(Phong p, DatPhong dp)
        {
            tb_maphong.Text = p.MaPhong.ToString();
            tb_tenphong.Text= p.TenPhong;
            dtp_ngayden.Value =dp.NgayNhanPhong;
            dtp_ngaydi.Value = dp.NgayTraPhong;
            tb_giaphong.Text = p.GiaPhong.ToString();
            tb_snluutru.Text = dp.SoNgayLuuTru.ToString();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form_timkiem_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btn_datphong_Click(object sender, EventArgs e)
        {
            Boolean check = true;
            int imkh = 0;
            if (kh==null)
            {
                string ht = tb_tenkh.Text;
                string cccd=tb_cccd.Text;
                string gmail= tb_gmail.Text;
                string dc=tb_diachi.Text;
                string sdt=tb_sdt.Text;
                if(ht=="" || cccd=="" || gmail=="" || dc=="" || sdt == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                    return;
                }
                kh = new KhachHang(0, ht, sdt, cccd, gmail, dc);
                imkh = ctrKH.AddKhachHang(kh);
                if(imkh==0)
                {
                    MessageBox.Show("Thêm khách hàng thất bại!");
                    check = false;
                }
            }
            else
            {
                imkh = kh.MaKH;
            }
            hd = new HoaDon(0,imkh,tienThanhToan,0,DateTime.Now,"");
            int mahd= ctrHd.AddHoaDon(hd);
            if(mahd==-1)
            {
                MessageBox.Show("Thêm hóa đơn thất bại!");
                check = false;
            }
            datp.MaHoaDon = mahd;
            if(ctrDp.AddDatPhong(datp)==false)
            {
                MessageBox.Show("Thêm đặt phòng thất bại!");
                check = false;
            }
            foreach (DichVu dv in lb_luachon.Items)
            {
                if(ctrCt.AddChiTietDichVu(mahd, dv.MaDichVu,dv.GiaDichVu)==false)
                {
                    MessageBox.Show("Thêm chi tiết dịch vụ thất bại!");
                    check = false;
                }
            }
            if (check == true)
            {
                MessageBox.Show("Đặt phòng thành công!");
                this.Close();
            }
        }

        private void tb_gmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_gmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                checkTTKH();
                e.Handled = true; // Optional: prevents the ding sound on Enter
            }
        }

        private void btn_themdv_Click(object sender, EventArgs e)
        {
            foreach (DichVu dv in lb_dichvu.SelectedItems)
            {
                if (!lb_luachon.Items.Contains(dv))
                {
                    lb_luachon.Items.Add(dv);
                    tienDV += dv.GiaDichVu;
                    tb_tiendv.Text = HienThiTien(tienDV);
                    tb_thanhtoan.Text = HienThiTien(tienPhong + tienDV);
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            foreach (DichVu dv in lb_luachon.SelectedItems)
            {
                lb_luachon.Items.Remove(dv);
                tienDV -= dv.GiaDichVu;
                tb_tiendv.Text = HienThiTien(tienDV);
                tb_thanhtoan.Text = HienThiTien(tienPhong + tienDV);
            }
        }
        public string HienThiTien(int gia)
        {
            string luuu = gia.ToString();
            StringBuilder kq = new StringBuilder();
            int count = 0;
            for (int i = luuu.Length - 1; i >= 0; i--)
            {
                kq.Insert(0, luuu[i]);
                count++;
                if (count == 3 && i != 0)
                {
                    kq.Insert(0, '.');
                    count = 0;
                }
            }
            return kq.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
