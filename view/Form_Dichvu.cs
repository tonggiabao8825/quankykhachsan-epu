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

namespace QuanLyKhachSan_Tung.view
{
    public partial class Form_Dichvu : Form
    {
        BindingSource bs = new BindingSource();
        Timer searchTimer = new Timer();
        DichVuController dichVuController = new DichVuController();
        public Form_Dichvu()
        {
            InitializeComponent();
            dgvDichVu.AutoGenerateColumns = false;
            colMaDichVu.DataPropertyName = "MaDV";
            colTenDichVu.DataPropertyName = "TenDV";
            colGiaDichVu.DataPropertyName = "Gia";
            dgvDichVu.Columns["colMaDichVu"].FillWeight = 15;
            dgvDichVu.Columns["colTenDichVu"].FillWeight = 50;
            dgvDichVu.Columns["colGiaDichVu"].FillWeight = 30;
            dgvDichVu.ReadOnly = true;
            LoadDichVuTimKiem();
            dgvDichVu.CellClick += dgvDichVu_CellClick;
            searchTimer.Interval = 300;
            searchTimer.Tick += SearchTimer_Tick;
            cbGia.TextChanged += cbGia_TextChanged;
        }
        private void LoadDichVuTimKiem()
        {
            DataTable dt = dichVuController.GetAllDataTable();
            bs.DataSource = dt;
            dgvDichVu.DataSource = bs;
        }

        private void cbGia_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();
            LoadFilteredData(cbGia.Text);
        }

        // Filter dựa trên tất cả cột
        private void LoadFilteredData(string keyword)
        {
            DataTable dt;
            if (string.IsNullOrWhiteSpace(keyword))
                dt = dichVuController.GetAllDataTable();
            else
                dt = dichVuController.TimKiemTatCaCot(keyword);

            bs.DataSource = dt;
            dgvDichVu.DataSource = bs;
        }
        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvDichVu.ClearSelection();
                dgvDichVu.Rows[e.RowIndex].Selected = true;
                DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];
                txtTenDichVu.Text = row.Cells["colTenDichVu"].Value.ToString();
                txtGiaDichVu.Text = row.Cells["colGiaDichVu"].Value.ToString();
            }
        }

        private void Form_Dichvu_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ TextBox
            string tenDV = txtTenDichVu.Text.Trim();
            string giaStr = txtGiaDichVu.Text.Trim();

            // 2. Validate
            if (string.IsNullOrEmpty(tenDV))
            {
                MessageBox.Show("Tên dịch vụ không được để trống!");
                txtTenDichVu.Focus();
                return;
            }

            if (!int.TryParse(giaStr, out int gia) || gia < 0)
            {
                MessageBox.Show("Giá dịch vụ phải là số nguyên lớn hơn hoặc bằng 0!");
                txtGiaDichVu.Focus();
                return;
            }

            if(dichVuController.IsTenDichVuExists(tenDV))
            {
                MessageBox.Show("Tên dịch vụ đã tồn tại. Vui lòng chọn tên khác.");
                txtTenDichVu.Focus();
                return;
            }

            // 3. Thêm vào database
            try
            {
                controller.DichVuController dichVuController = new controller.DichVuController();
                dichVuController.InsertDichVu(tenDV, gia);
                MessageBox.Show("Thêm dịch vụ thành công!");
                // 4. Load lại DataGridView
                LoadDichVuTimKiem();

                // 5. Xóa textbox để nhập tiếp
                txtTenDichVu.Clear();
                txtGiaDichVu.Clear();
                txtTenDichVu.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message);
            }
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {

            if (dgvDichVu.SelectedRows.Count == 0 || dgvDichVu.SelectedRows.Count > 1)
            {
                MessageBox.Show("Vui lòng chọn đúng dịch vụ để sửa.");
                return;
            }
            DataGridViewRow selectedRow = dgvDichVu.SelectedRows[0];
            int maDichVu = Convert.ToInt32(selectedRow.Cells["colMaDichVu"].Value);
            string tenDV = txtTenDichVu.Text.Trim();
            string giaStr = txtGiaDichVu.Text.Trim();
            if (string.IsNullOrEmpty(tenDV))
            {
                MessageBox.Show("Tên dịch vụ không được để trống!");
                txtTenDichVu.Focus();
                return;
            }
            if (!int.TryParse(giaStr, out int gia) || gia < 0)
            {
                MessageBox.Show("Giá dịch vụ phải là số nguyên lớn hơn hoặc bằng 0!");
                txtGiaDichVu.Focus();
                return;
            }  
            try
            {
                controller.DichVuController dichVuController = new controller.DichVuController();
                dichVuController.Update(maDichVu, tenDV, gia);
                MessageBox.Show("Cập nhật dịch vụ thành công!");
                LoadDichVuTimKiem();
                txtTenDichVu.Clear();
                txtGiaDichVu.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật dịch vụ: " + ex.Message);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvDichVu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để xóa.");
                return;
            }
            DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa {dgvDichVu.SelectedRows.Count} dịch vụ không?",
                                      "Xác nhận",
                                      MessageBoxButtons.YesNo,
                                      MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;
            try
            {
                controller.DichVuController dichVuController = new controller.DichVuController();
                foreach (DataGridViewRow row in dgvDichVu.SelectedRows)
                {
                    int maDichVu = Convert.ToInt32(row.Cells["colMaDichVu"].Value);
                    dichVuController.Delete(maDichVu);
                }
                MessageBox.Show("Xóa dịch vụ thành công!");
                LoadDichVuTimKiem();
                txtTenDichVu.Clear();
                txtGiaDichVu.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa dịch vụ: " + ex.Message);
            }
        }



        private void cbGia_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTimGia_Click(object sender, EventArgs e)
        {
            string giaSegment = "all";

            switch (cbGia.SelectedIndex)
            {
                case 1: giaSegment = "low"; break;
                case 2: giaSegment = "medium"; break;
                case 3: giaSegment = "high"; break;
            }

            DichVuController controller = new DichVuController();
            dgvDichVu.DataSource = controller.TimKiemTheoPhanKhucGia(giaSegment);
        }
    }
}
