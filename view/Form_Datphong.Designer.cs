namespace QuanLyKhachSan_Tung.view
{
    partial class Form_Datphong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_header = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_lammoi = new System.Windows.Forms.Button();
            this.btn_chitiet = new System.Windows.Forms.Button();
            this.btn_timkiem = new System.Windows.Forms.Button();
            this.btn_datphong = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dtp_ngaydi = new System.Windows.Forms.DateTimePicker();
            this.dtp_ngayden = new System.Windows.Forms.DateTimePicker();
            this.panel_body = new System.Windows.Forms.Panel();
            this.lsv_dsphong = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel_header.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel_body.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_header
            // 
            this.panel_header.Controls.Add(this.flowLayoutPanel1);
            this.panel_header.Controls.Add(this.label2);
            this.panel_header.Controls.Add(this.label1);
            this.panel_header.Controls.Add(this.dtp_ngaydi);
            this.panel_header.Controls.Add(this.dtp_ngayden);
            this.panel_header.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_header.Location = new System.Drawing.Point(0, 0);
            this.panel_header.Margin = new System.Windows.Forms.Padding(4);
            this.panel_header.Name = "panel_header";
            this.panel_header.Size = new System.Drawing.Size(1699, 138);
            this.panel_header.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.btn_lammoi);
            this.flowLayoutPanel1.Controls.Add(this.btn_chitiet);
            this.flowLayoutPanel1.Controls.Add(this.btn_timkiem);
            this.flowLayoutPanel1.Controls.Add(this.btn_datphong);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(1057, 51);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(630, 53);
            this.flowLayoutPanel1.TabIndex = 8;
            // 
            // btn_lammoi
            // 
            this.btn_lammoi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_lammoi.Location = new System.Drawing.Point(4, 4);
            this.btn_lammoi.Margin = new System.Windows.Forms.Padding(4);
            this.btn_lammoi.Name = "btn_lammoi";
            this.btn_lammoi.Size = new System.Drawing.Size(148, 49);
            this.btn_lammoi.TabIndex = 7;
            this.btn_lammoi.Text = "Làm mới";
            this.btn_lammoi.UseVisualStyleBackColor = true;
            this.btn_lammoi.Click += new System.EventHandler(this.btn_lammoi_Click);
            // 
            // btn_chitiet
            // 
            this.btn_chitiet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_chitiet.Location = new System.Drawing.Point(160, 4);
            this.btn_chitiet.Margin = new System.Windows.Forms.Padding(4);
            this.btn_chitiet.Name = "btn_chitiet";
            this.btn_chitiet.Size = new System.Drawing.Size(148, 49);
            this.btn_chitiet.TabIndex = 6;
            this.btn_chitiet.Text = "Chi Tiết";
            this.btn_chitiet.UseVisualStyleBackColor = true;
            this.btn_chitiet.Click += new System.EventHandler(this.btn_chitiet_Click);
            // 
            // btn_timkiem
            // 
            this.btn_timkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_timkiem.Location = new System.Drawing.Point(316, 4);
            this.btn_timkiem.Margin = new System.Windows.Forms.Padding(4);
            this.btn_timkiem.Name = "btn_timkiem";
            this.btn_timkiem.Size = new System.Drawing.Size(148, 49);
            this.btn_timkiem.TabIndex = 5;
            this.btn_timkiem.Text = "Tìm kiếm";
            this.btn_timkiem.UseVisualStyleBackColor = true;
            this.btn_timkiem.Click += new System.EventHandler(this.btn_timkiem_Click_1);
            // 
            // btn_datphong
            // 
            this.btn_datphong.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_datphong.Location = new System.Drawing.Point(472, 4);
            this.btn_datphong.Margin = new System.Windows.Forms.Padding(4);
            this.btn_datphong.Name = "btn_datphong";
            this.btn_datphong.Size = new System.Drawing.Size(148, 49);
            this.btn_datphong.TabIndex = 4;
            this.btn_datphong.Text = "Đặt phòng";
            this.btn_datphong.UseVisualStyleBackColor = true;
            this.btn_datphong.Click += new System.EventHandler(this.btn_timkiem_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(600, 75);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Ngày đi:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(118, 75);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(112, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ngày đến:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dtp_ngaydi
            // 
            this.dtp_ngaydi.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ngaydi.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ngaydi.Location = new System.Drawing.Point(700, 70);
            this.dtp_ngaydi.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_ngaydi.Name = "dtp_ngaydi";
            this.dtp_ngaydi.Size = new System.Drawing.Size(350, 30);
            this.dtp_ngaydi.TabIndex = 1;
            // 
            // dtp_ngayden
            // 
            this.dtp_ngayden.CalendarFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ngayden.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_ngayden.Location = new System.Drawing.Point(238, 70);
            this.dtp_ngayden.Margin = new System.Windows.Forms.Padding(4);
            this.dtp_ngayden.Name = "dtp_ngayden";
            this.dtp_ngayden.Size = new System.Drawing.Size(347, 30);
            this.dtp_ngayden.TabIndex = 0;
            this.dtp_ngayden.ValueChanged += new System.EventHandler(this.dtp_ngayden_ValueChanged);
            // 
            // panel_body
            // 
            this.panel_body.Controls.Add(this.lsv_dsphong);
            this.panel_body.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_body.Location = new System.Drawing.Point(0, 138);
            this.panel_body.Margin = new System.Windows.Forms.Padding(4);
            this.panel_body.Name = "panel_body";
            this.panel_body.Size = new System.Drawing.Size(1699, 613);
            this.panel_body.TabIndex = 1;
            this.panel_body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // lsv_dsphong
            // 
            this.lsv_dsphong.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.lsv_dsphong.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsv_dsphong.FullRowSelect = true;
            this.lsv_dsphong.GridLines = true;
            this.lsv_dsphong.HideSelection = false;
            this.lsv_dsphong.Location = new System.Drawing.Point(123, 61);
            this.lsv_dsphong.Margin = new System.Windows.Forms.Padding(4);
            this.lsv_dsphong.Name = "lsv_dsphong";
            this.lsv_dsphong.Size = new System.Drawing.Size(1472, 524);
            this.lsv_dsphong.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsv_dsphong.TabIndex = 0;
            this.lsv_dsphong.UseCompatibleStateImageBehavior = false;
            this.lsv_dsphong.View = System.Windows.Forms.View.Details;
            this.lsv_dsphong.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lsv_dsphong_MouseClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã phòng";
            this.columnHeader1.Width = 110;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Tên phòng";
            this.columnHeader2.Width = 150;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Loại phòng";
            this.columnHeader3.Width = 200;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Sức chứa";
            this.columnHeader4.Width = 200;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Tiện ích";
            this.columnHeader5.Width = 250;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Giá phòng";
            this.columnHeader6.Width = 190;
            // 
            // Form_Datphong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1699, 751);
            this.Controls.Add(this.panel_body);
            this.Controls.Add(this.panel_header);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form_Datphong";
            this.Text = "Form_Datphong";
            this.Load += new System.EventHandler(this.Form_Datphong_Load);
            this.panel_header.ResumeLayout(false);
            this.panel_header.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel_body.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_header;
        private System.Windows.Forms.Panel panel_body;
        private System.Windows.Forms.DateTimePicker dtp_ngayden;
        private System.Windows.Forms.DateTimePicker dtp_ngaydi;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_datphong;
        private System.Windows.Forms.ListView lsv_dsphong;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.Button btn_lammoi;
        private System.Windows.Forms.Button btn_chitiet;
        private System.Windows.Forms.Button btn_timkiem;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}