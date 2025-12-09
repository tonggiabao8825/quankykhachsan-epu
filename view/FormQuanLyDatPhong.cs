using QuanLyKhachSan_Tung.model;
using QuanLyKhachSan_Tung.controller;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using System.IO;

namespace QuanLyKhachSan_Tung.view
{
    public partial class FormQuanLyDatPhong : Form
    {
        private QuanLyDatPhongCtrl _controller;
        private HoaDonController _hoaDonController;
     private DatPhongController _datPhongController;
        private Label lblThongTinChon;
        private DataGridView dgvLichSu;
      private QuanLyDatPhong _currentBooking;

        public FormQuanLyDatPhong()
        {
  InitializeComponent();
         _controller = new QuanLyDatPhongCtrl();
       _hoaDonController = new HoaDonController();
 _datPhongController = new DatPhongController();
   
        // tham khảo chức năng tạo thanh cuộn cho groupbox
            Panel panelScroll = new Panel
{
             Dock = DockStyle.Fill,
        AutoScroll = true,
                BackColor = Color.White,
 BorderStyle = BorderStyle.None
            };
      groupBox1.Controls.Add(panelScroll);

      lblThongTinChon = new Label
            {
     Location = new Point(10, 10),
         Size = new Size(800, 600),
      Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
     ForeColor = Color.Black,
         BackColor = Color.White,
       Text = "Chọn một phòng để xem chi tiết",
              AutoSize = true,
   MaximumSize = new Size(800, 0),
     Padding = new Padding(15)
    };
  panelScroll.Controls.Add(lblThongTinChon);

    dgvLichSu = new DataGridView
            {
          Dock = DockStyle.Fill,
    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
           ReadOnly = true,
         AllowUserToAddRows = false,
     AllowUserToDeleteRows = false,
              SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            groupBox2.Controls.Add(dgvLichSu);

         refreshBtn.Click += RefreshBtn_Click;
     showAllBtn.Click += ShowAllBtn_Click;
            exportBtn.Click += ExportBtn_Click;
         paymentBtn.Click += PaymentBtn_Click;
 cancelBtn.Click += CancelBtn_Click;

       LoadData();
    LoadLichSuBooking();
        }

        private void PaymentBtn_Click(object sender, EventArgs e)
        {
    if (_currentBooking == null)
 {
      MessageBox.Show("Vui lòng chọn một phòng trước khi thanh toán!",
"Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
   return;
         }

      // Kiểm tra số ngày còn lại
            int soNgayConLai = _currentBooking.SoNgayConLai;

            if (soNgayConLai == 0)
            {
                // Đã đến ngày checkout, cho phép thanh toán
      // TODO: Chuyển sang form thanh toán
  // Tạm thời hiển thị dialog xác nhận
    string message = $"XÁC NHẬN THANH TOÁN & CHECKOUT\n\n" +
    $"Khách hàng: {_currentBooking.TenKH}\n" +
      $"Phòng: {_currentBooking.TenPhong}\n" +
      $"Số ngày ở: {_currentBooking.SoNgayO} ngày\n" +
         $"Tổng tiền: {_currentBooking.TongTien:N0} VNĐ\n\n" +
             $"Xác nhận thanh toán và checkout?";

        DialogResult result = MessageBox.Show(message, "Xác nhận thanh toán",
   MessageBoxButtons.YesNo, MessageBoxIcon.Question);

             if (result == DialogResult.Yes)
                {
   // Cập nhật trạng thái hóa đơn
    bool success = _hoaDonController.UpdateHoaDonCheckout(_currentBooking.MaHoaDon);

       if (success)
    {
         MessageBox.Show("✅ Thanh toán thành công!\n\n" +
  "Phòng đang trong trạng thái dọn dẹp (5 giờ).",
               "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

   // Cập nhật danh sách phòng vừa checkout
      _controller.GetPhongVuaCheckout();

            // Làm mới dữ liệu
               LoadData();
          LoadLichSuBooking();
   _currentBooking = null;
       lblThongTinChon.Text = "Chọn một phòng để xem chi tiết";
       lblThongTinChon.ForeColor = Color.Black;
        }
      else
  {
         MessageBox.Show("Có lỗi xảy ra khi thanh toán. Vui lòng thử lại!",
            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
           }
         }
            }
            else
            {
     // Chưa đến ngày checkout
  MessageBox.Show(
  $"⚠️ KHÔNG THỂ THANH TOÁN\n\n" +
        $"Phòng {_currentBooking.TenPhong} chưa đến ngày trả phòng!\n" +
     $"Số ngày còn lại: {soNgayConLai} ngày\n" +
             $"Ngày trả phòng: {_currentBooking.NgayTraPhong:dd/MM/yyyy}\n\n" +
           $"Nếu muốn checkout sớm, vui lòng HỦY PHÒNG.",
       "Cảnh báo", 
          MessageBoxButtons.OK, 
             MessageBoxIcon.Warning);
    }
      }

  private void LoadData()
        {
            // Reset
      flowLayoutPanel1.Controls.Clear();
       //getData()
            List<string> tatCaPhong = _controller.GetAllRoomNumbers();
        List<QuanLyDatPhong> lichDat = _controller.GetData();
     List<string> phongVuaTra = _controller.GetPhongVuaCheckout();

       foreach (string tenPhong in tatCaPhong)
  {
     string trangThaiHienThi = "trống";
     string tenKhachHienThi = "";

   // Kiểm tra nếu phòng đang trong trạng thái dọn dẹp
  bool isDangDonDep = phongVuaTra.Contains(tenPhong);

var booking = lichDat.FirstOrDefault(b => b.TenPhong == tenPhong);

 if (isDangDonDep)
       {
    // Phòng vừa checkout, đang dọn dẹp
   trangThaiHienThi = "đang dọn dẹp";
    tenKhachHienThi = "Đang dọn dẹp";
  }
  else if (booking != null)
      {
      tenKhachHienThi = booking.TenKH;
        trangThaiHienThi = (booking.NgayNhanPhong.Date <= DateTime.Now.Date) ? "đang ở" : "đặt trước";
        }

     UC_Phong_Custom card = new UC_Phong_Custom();

    card.SetThongTin(tenPhong, tenPhong, trangThaiHienThi, tenKhachHienThi);
         card.Margin = new Padding(10);
     card.OnSelect += (s, e) =>
      {
     // Nếu phòng đang dọn dẹp, không cho chọn
if (isDangDonDep)
  {
     StringBuilder info = new StringBuilder();
      info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
  info.AppendLine("  THÔNG TIN PHÒNG");
    info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
       info.AppendLine();
       info.AppendLine($"🏨  Phòng: {tenPhong}");
  info.AppendLine();
 info.AppendLine("🧹  Trạng Thái: ĐANG DỌN DẸP");
    info.AppendLine();
      info.AppendLine("📌  Phòng này vừa được checkout và đang trong quá trình dọn dẹp.");
     info.AppendLine("    Vui lòng chờ khoảng 5 giờ để phòng sẵn sàng cho khách tiếp theo.");
  info.AppendLine();
info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

           lblThongTinChon.Text = info.ToString();
   lblThongTinChon.ForeColor = Color.Gray;
      _currentBooking = null;
     return;
 }

     if (booking != null)
{
     // Lưu booking hiện tại
    _currentBooking = booking;

      // Tính số ngày còn lại
       int soNgayConLai = booking.SoNgayConLai;
                  string trangThaiPhong = (booking.NgayNhanPhong.Date <= DateTime.Now.Date) ? "ĐANG Ở" : "ĐÃ ĐẶT TRƯỚC";
 Color mauTrangThai = (booking.NgayNhanPhong.Date <= DateTime.Now.Date) ? Color.FromArgb(220, 53, 69) : Color.FromArgb(0, 123, 255);

      StringBuilder info = new StringBuilder();

     // Header
          info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            info.AppendLine($"  THÔNG TIN CHI TIẾT ĐẶT PHÒNG - MÃ HĐ: {booking.MaHoaDon}");
      info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
     info.AppendLine();

      // Thông tin phòng
              info.AppendLine("🏨  THÔNG TIN PHÒNG");
 info.AppendLine("─────────────────────────────────────────────────────────────");
      info.AppendLine($"   Mã Phòng      : {booking.MaPhong}");
   info.AppendLine($"   Tên Phòng: {booking.TenPhong}");
      info.AppendLine($"   Giá Phòng     : {booking.GiaPhong:N0} VNĐ / đêm");
    info.AppendLine($"   Trạng Thái    : {trangThaiPhong}");
 info.AppendLine();

        // Thông tin khách hàng
    info.AppendLine("👤  THÔNG TIN KHÁCH HÀNG");
   info.AppendLine("─────────────────────────────────────────────────────────────");
   info.AppendLine($"   Mã Khách Hàng      : {booking.MaKH}");
      info.AppendLine($"   Họ và Tên          : {booking.TenKH}");
    info.AppendLine($"   Email  : {booking.Gmail}");
  info.AppendLine($"   Số Điện Thoại      : {booking.SoDT}");
  info.AppendLine();

          // Thông tin đặt phòng
   info.AppendLine("📅  THÔNG TIN ĐẶT PHÒNG");
        info.AppendLine("─────────────────────────────────────────────────────────────");
   info.AppendLine($"Ngày Nhận Phòng    : {booking.NgayNhanPhong:dddd, dd/MM/yyyy}");
         info.AppendLine($"   Ngày Trả Phòng     : {booking.NgayTraPhong:dddd, dd/MM/yyyy}");
      info.AppendLine($"   Tổng Số Ngày Ở     : {booking.SoNgayO} ngày");
  info.AppendLine($"   Số Ngày Còn Lại    : {soNgayConLai} ngày");
     info.AppendLine();

  // Thông tin thanh toán
     info.AppendLine("💰  THÔNG TIN THANH TOÁN");
          info.AppendLine("─────────────────────────────────────────────────────────────");
         info.AppendLine($"   Đơn Giá: {booking.GiaPhong:N0} VNĐ × {booking.SoNgayO} ngày");
info.AppendLine($"   TỔNG TIỀN      : {booking.TongTien:N0} VNĐ");
         info.AppendLine();

            // Kiểm tra nếu số ngày còn lại = 0 thì hiển thị thông báo có thể thanh toán
  if (soNgayConLai == 0)
 {
     info.AppendLine("⚠️  THÔNG BÁO: Đã đến ngày trả phòng!");
info.AppendLine("   Vui lòng nhấn nút THANH TOÁN để checkout.");
       mauTrangThai = Color.FromArgb(255, 193, 7); // Màu vàng warning
  }
  else
       {
  info.AppendLine("📌  LƯU Ý: Chưa đến ngày checkout!");
     info.AppendLine("   Nếu muốn checkout sớm, vui lòng hủy phòng.");
             }

         info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

lblThongTinChon.Text = info.ToString();
   lblThongTinChon.ForeColor = mauTrangThai;
   }
         else
     {
    // Reset khi chọn phòng trống
      _currentBooking = null;

 // Hiển thị thông tin phòng trống
   StringBuilder info = new StringBuilder();

      info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
     info.AppendLine("  THÔNG TIN PHÒNG");
    info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
     info.AppendLine();
     info.AppendLine($"🏨  Phòng: {tenPhong}");
   info.AppendLine();
       info.AppendLine("✅  Trạng Thái: SẴN SÀNG");
info.AppendLine();
    info.AppendLine("📌  Phòng này hiện đang trống và có thể đặt ngay");
 info.AppendLine();
   info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

    lblThongTinChon.Text = info.ToString();
      lblThongTinChon.ForeColor = Color.FromArgb(40, 167, 69);
           }
    };

    flowLayoutPanel1.Controls.Add(card);
        }
  }

        private void LoadLichSuBooking()
        {
            try
            {
                List<QuanLyDatPhong> lichDat = _controller.GetData();

                dgvLichSu.DataSource = null;
                dgvLichSu.DataSource = lichDat;

                if (dgvLichSu.Columns.Count > 0)
                //tối nay tôi sẽ fix cho đoạn này sạch hơn, gọi hai lần nhìn hơi bẩn code
                {
                    if (dgvLichSu.Columns.Contains("MaKH"))
                        dgvLichSu.Columns["MaKH"].Visible = false;
                    if (dgvLichSu.Columns.Contains("CCCD"))
                        dgvLichSu.Columns["CCCD"].Visible = false;
                    if (dgvLichSu.Columns.Contains("MaPhong"))
                        dgvLichSu.Columns["MaPhong"].Visible = false;
                    if (dgvLichSu.Columns.Contains("GiaPhong"))
                        dgvLichSu.Columns["GiaPhong"].Visible = false;
                    if (dgvLichSu.Columns.Contains("MaHoaDon"))
                        dgvLichSu.Columns["MaHoaDon"].Visible = false;
                    if (dgvLichSu.Columns.Contains("SoNgayConLai"))
                        dgvLichSu.Columns["SoNgayConLai"].Visible = false;
                    if (dgvLichSu.Columns.Contains("TongTien"))
                        dgvLichSu.Columns["TongTien"].Visible = false;
                    if (dgvLichSu.Columns.Contains("TrangThai"))
                        dgvLichSu.Columns["TrangThai"].Visible = false;

                    if (dgvLichSu.Columns.Contains("TenKH"))
                        dgvLichSu.Columns["TenKH"].HeaderText = "Khách hàng";
                    if (dgvLichSu.Columns.Contains("Gmail"))
                        dgvLichSu.Columns["Gmail"].HeaderText = "Email";
                    if (dgvLichSu.Columns.Contains("SoDT"))
                        dgvLichSu.Columns["SoDT"].HeaderText = "SĐT";
                    if (dgvLichSu.Columns.Contains("TenPhong"))
                        dgvLichSu.Columns["TenPhong"].HeaderText = "Phòng";
                    if (dgvLichSu.Columns.Contains("NgayNhanPhong"))
                    {
                        dgvLichSu.Columns["NgayNhanPhong"].HeaderText = "Check-in";
                        dgvLichSu.Columns["NgayNhanPhong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvLichSu.Columns.Contains("NgayTraPhong"))
                    {
                        dgvLichSu.Columns["NgayTraPhong"].HeaderText = "Check-out";
                        dgvLichSu.Columns["NgayTraPhong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvLichSu.Columns.Contains("SoNgayO"))
                        dgvLichSu.Columns["SoNgayO"].HeaderText = "Số ngày";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử booking: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
                LoadLichSuBooking();
                lblThongTinChon.Text = "Chọn một phòng để xem chi tiết";
                lblThongTinChon.ForeColor = Color.Black;
                MessageBox.Show("Đã làm mới dữ liệu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới: " + ex.Message,
              "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAllBtn_Click(object sender, EventArgs e)
        {
            try
            {
                List<QuanLyDatPhong> allData = _controller.getAllData();
                dgvLichSu.DataSource = null;
                dgvLichSu.DataSource = allData;

                // Đặt tên cột - CHỈ HIỂN THỊ THÔNG TIN QUAN TRỌNG
                if (dgvLichSu.Columns.Count > 0)
                {
                    // Ẩn các cột không cần thiết
                    if (dgvLichSu.Columns.Contains("MaKH"))
                        dgvLichSu.Columns["MaKH"].Visible = false;
                    if (dgvLichSu.Columns.Contains("CCCD"))
                        dgvLichSu.Columns["CCCD"].Visible = false;
                    if (dgvLichSu.Columns.Contains("MaPhong"))
                        dgvLichSu.Columns["MaPhong"].Visible = false;
                    if (dgvLichSu.Columns.Contains("GiaPhong"))
                        dgvLichSu.Columns["GiaPhong"].Visible = false;
                    if (dgvLichSu.Columns.Contains("MaHoaDon"))
                        dgvLichSu.Columns["MaHoaDon"].Visible = false;
                    if (dgvLichSu.Columns.Contains("SoNgayConLai"))
                        dgvLichSu.Columns["SoNgayConLai"].Visible = false;
                    if (dgvLichSu.Columns.Contains("TongTien"))
                        dgvLichSu.Columns["TongTien"].Visible = false;
                    if (dgvLichSu.Columns.Contains("TrangThai"))
                        dgvLichSu.Columns["TrangThai"].Visible = false;
                    // format các cột quan trọng
                    if (dgvLichSu.Columns.Contains("TenKH"))
                        dgvLichSu.Columns["TenKH"].HeaderText = "Khách hàng";
                    if (dgvLichSu.Columns.Contains("Gmail"))
                        dgvLichSu.Columns["Gmail"].HeaderText = "Email";
                    if (dgvLichSu.Columns.Contains("SoDT"))
                        dgvLichSu.Columns["SoDT"].HeaderText = "SĐT";
                    if (dgvLichSu.Columns.Contains("TenPhong"))
                        dgvLichSu.Columns["TenPhong"].HeaderText = "Phòng";
                    if (dgvLichSu.Columns.Contains("NgayNhanPhong"))
                    {
                        dgvLichSu.Columns["NgayNhanPhong"].HeaderText = "Check-in";
                        dgvLichSu.Columns["NgayNhanPhong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvLichSu.Columns.Contains("NgayTraPhong"))
                    {
                        dgvLichSu.Columns["NgayTraPhong"].HeaderText = "Check-out";
                        dgvLichSu.Columns["NgayTraPhong"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                    if (dgvLichSu.Columns.Contains("SoNgayO"))
                        dgvLichSu.Columns["SoNgayO"].HeaderText = "Số ngày";
                    if (dgvLichSu.Columns.Contains("SoNgayConLai"))
                        dgvLichSu.Columns["SoNgayConLai"].HeaderText = "Còn lại";
                    if (dgvLichSu.Columns.Contains("TongTien"))
                    {
                        dgvLichSu.Columns["TongTien"].HeaderText = "Tổng tiền";
                        dgvLichSu.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                    }
                    if (dgvLichSu.Columns.Contains("TrangThai"))
                        dgvLichSu.Columns["TrangThai"].Visible = false;
                }

                MessageBox.Show($"Đã tải {allData.Count} bản ghi lịch sử đặt phòng!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải toàn bộ dữ liệu: " + ex.Message,
       "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLichSu.Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo",
                         MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                    FilterIndex = 1,
                    RestoreDirectory = true,
                    FileName = $"LichSuDatPhong_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        List<string> headers = new List<string>();
                        foreach (DataGridViewColumn column in dgvLichSu.Columns)
                        {
                            headers.Add(column.HeaderText);
                        }
                        sw.WriteLine(string.Join(",", headers));

                        foreach (DataGridViewRow row in dgvLichSu.Rows)
                        {
                            if (row.IsNewRow) continue;

                            List<string> cells = new List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                string value = cell.Value?.ToString() ?? "";
                                if (value.Contains(","))
                                {
                                    value = $"\"{value}\"";
                                }
                                cells.Add(value);
                            }
                            sw.WriteLine(string.Join(",", cells));
                        }
                    }

                    MessageBox.Show($"Xuất file thành công!\nĐường dẫn: {saveFileDialog.FileName}",
                  "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (MessageBox.Show("Bạn có muốn mở file vừa xuất?", "Xác nhận",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(saveFileDialog.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất file: " + ex.Message,
             "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormQuanLyDatPhong_Load(object sender, EventArgs e)
        {

        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
  if (_currentBooking == null)
    {
 MessageBox.Show("Vui lòng chọn một phòng trước khi hủy!",
          "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
      return;
            }

      // Tính số ngày đã ở (từ ngày nhận phòng đến hôm nay)
DateTime ngayHienTai = DateTime.Now.Date;
     DateTime ngayNhan = _currentBooking.NgayNhanPhong.Date;
            DateTime ngayTraDuKien = _currentBooking.NgayTraPhong.Date;

  // Kiểm tra nếu chưa đến ngày nhận phòng
     if (ngayHienTai < ngayNhan)
       {
    MessageBox.Show("Chưa thể hủy phòng vì chưa đến ngày nhận phòng!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
   }

            // Kiểm tra nếu đã đến ngày checkout
     if (_currentBooking.SoNgayConLai == 0)
        {
   MessageBox.Show("Phòng đã đến ngày trả! Vui lòng sử dụng chức năng THANH TOÁN.",
       "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
       return;
    }

            // Tính số ngày đã ở thực tế
         int soNgayDaO = (ngayHienTai - ngayNhan).Days + 1; // +1 để tính cả hôm nay
            int soNgayConLai = _currentBooking.SoNgayConLai;

            // Sử dụng hàm TinhTien từ model để tính tiền
    decimal tienThucTe = _currentBooking.TinhTien(
                _currentBooking.GiaPhong,
                soNgayDaO,
      soNgayConLai
  );

            // Hiển thị thông tin hủy phòng
   StringBuilder message = new StringBuilder();
            message.AppendLine("📋 XÁC NHẬN HỦY PHÒNG (EARLY CHECKOUT)");
    message.AppendLine();
  message.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
     message.AppendLine($"👤 Khách hàng: {_currentBooking.TenKH}");
       message.AppendLine($"🏨 Phòng: {_currentBooking.TenPhong}");
            message.AppendLine();
  message.AppendLine("📅 THÔNG TIN THỜI GIAN:");
          message.AppendLine($"   • Ngày nhận phòng: {ngayNhan:dd/MM/yyyy}");
        message.AppendLine($"   • Ngày trả dự kiến: {ngayTraDuKien:dd/MM/yyyy}");
      message.AppendLine($"   • Ngày hủy (hôm nay): {ngayHienTai:dd/MM/yyyy}");
 message.AppendLine();
     message.AppendLine($"   • Số ngày đã ở: {soNgayDaO} ngày");
         message.AppendLine($"   • Số ngày còn lại: {soNgayConLai} ngày");
       message.AppendLine();
            message.AppendLine("💰 TÍNH TOÁN GIÁ:");
  message.AppendLine($"   • Giá phòng: {_currentBooking.GiaPhong:N0} VNĐ/đêm");
       message.AppendLine($"   • Tiền phòng ({soNgayDaO} ngày): {_currentBooking.GiaPhong * soNgayDaO:N0} VNĐ");

   if (soNgayConLai > 1)
            {
         decimal tienPhat = (_currentBooking.GiaPhong * soNgayConLai) * 0.5m;
                message.AppendLine($"   • Phí hủy sớm (50%): {tienPhat:N0} VNĐ");
            }

            message.AppendLine();
            message.AppendLine($"   💵 TỔNG TIỀN PHẢI TRẢ: {tienThucTe:N0} VNĐ");
    message.AppendLine();
            message.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");
            message.AppendLine();
            message.AppendLine("⚠️ Bạn có chắc chắn muốn hủy phòng này?");

    DialogResult result = MessageBox.Show(
  message.ToString(),
           "Xác nhận hủy phòng",
            MessageBoxButtons.YesNo,
          MessageBoxIcon.Question
            );

        if (result == DialogResult.Yes)
         {
           // Cập nhật database
                bool success = _datPhongController.UpdateCancelBooking(
       _currentBooking.MaHoaDon,
      soNgayDaO,
    tienThucTe
       );

if (success)
                {
             MessageBox.Show(
             "✅ Hủy phòng thành công!\n\n" +
$"Số tiền thanh toán: {tienThucTe:N0} VNĐ\n" +
                "Phòng đang trong trạng thái dọn dẹp (5 giờ).",
         "Thành công",
      MessageBoxButtons.OK,
     MessageBoxIcon.Information
      );

// Cập nhật danh sách phòng vừa checkout
        _controller.GetPhongVuaCheckout();

        // Làm mới dữ liệu
      LoadData();
    LoadLichSuBooking();
       _currentBooking = null;
        lblThongTinChon.Text = "Chọn một phòng để xem chi tiết";
         lblThongTinChon.ForeColor = Color.Black;
          }
         else
    {
     MessageBox.Show(
                 "Có lỗi xảy ra khi hủy phòng. Vui lòng thử lại!",
   "Lỗi",
              MessageBoxButtons.OK,
       MessageBoxIcon.Error
          );
                }
      }
        }
    }
}
