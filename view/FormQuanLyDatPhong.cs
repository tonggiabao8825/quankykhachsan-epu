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
        private Label lblThongTinChon;
        private DataGridView dgvLichSu;

        public FormQuanLyDatPhong()
        {
            InitializeComponent();
            _controller = new QuanLyDatPhongCtrl();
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

            LoadData();
            LoadLichSuBooking();
        }

        private void LoadData()
        {
            // Reset
            flowLayoutPanel1.Controls.Clear();
            //getData()
            List<string> tatCaPhong = _controller.GetAllRoomNumbers();
            List<QuanLyDatPhong> lichDat = _controller.GetData();

            foreach (string tenPhong in tatCaPhong)
            {
                string trangThaiHienThi = "trống";
                string tenKhachHienThi = "";

                var booking = lichDat.FirstOrDefault(b => b.TenPhong == tenPhong);
                if (booking != null)
                {
                    tenKhachHienThi = booking.TenKH;
                    trangThaiHienThi = (booking.NgayNhanPhong.Date <= DateTime.Now.Date) ? "đang ở" : "đặt trước";
                }

                UC_Phong_Custom card = new UC_Phong_Custom();

                card.SetThongTin(tenPhong, tenPhong, trangThaiHienThi, tenKhachHienThi);
                card.Margin = new Padding(10);
                card.OnSelect += (s, e) =>
      {
          if (booking != null)
          {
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
              info.AppendLine($"   Mã Phòng       : {booking.MaPhong}");
              info.AppendLine($"   Tên Phòng          : {booking.TenPhong}");
              info.AppendLine($"   Giá Phòng          : {booking.GiaPhong:N0} VNĐ / đêm");
              info.AppendLine($"   Trạng Thái         : {trangThaiPhong}");
              info.AppendLine();

              // Thông tin khách hàng
              info.AppendLine("👤  THÔNG TIN KHÁCH HÀNG");
              info.AppendLine("─────────────────────────────────────────────────────────────");
              info.AppendLine($"   Mã Khách Hàng      : {booking.MaKH}");
              info.AppendLine($"   Họ và Tên          : {booking.TenKH}");
              info.AppendLine($"   Email          : {booking.Gmail}");
              info.AppendLine($"   Số Điện Thoại      : {booking.SoDT}");
              info.AppendLine();

              // Thông tin đặt phòng
              info.AppendLine("📅  THÔNG TIN ĐẶT PHÒNG");
              info.AppendLine("─────────────────────────────────────────────────────────────");
              info.AppendLine($"   Ngày Nhận Phòng    : {booking.NgayNhanPhong:dddd, dd/MM/yyyy}");
              info.AppendLine($"   Ngày Trả Phòng     : {booking.NgayTraPhong:dddd, dd/MM/yyyy}");
              info.AppendLine($"   Tổng Số Ngày Ở     : {booking.SoNgayO} ngày");
              info.AppendLine($"   Số Ngày Còn Lại    : {soNgayConLai} ngày");
              info.AppendLine();

              // Thông tin thanh toán
              info.AppendLine("💰  THÔNG TIN THANH TOÁN");
              info.AppendLine("─────────────────────────────────────────────────────────────");
              info.AppendLine($"   Đơn Giá            : {booking.GiaPhong:N0} VNĐ × {booking.SoNgayO} ngày");
              info.AppendLine($"   TỔNG TIỀN        : {booking.TongTien:N0} VNĐ");
              info.AppendLine("━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━");

              lblThongTinChon.Text = info.ToString();
              lblThongTinChon.ForeColor = mauTrangThai;
          }
          else
          {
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
    }
}
