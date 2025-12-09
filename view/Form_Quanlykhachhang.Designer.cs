namespace QuanLyKhachSan_Tung.view
{
    partial class Form_Quanlykhachhang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Quanlykhachhang));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lsv_khachhang = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel2 = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.pic_pdf = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_locten = new System.Windows.Forms.TextBox();
            this.txt_timkiem = new System.Windows.Forms.TextBox();
            this.pic_csv = new System.Windows.Forms.PictureBox();
            this.pic_locten = new System.Windows.Forms.PictureBox();
            this.pic_timkiem = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.pic_lammoi = new System.Windows.Forms.PictureBox();
            this.txt_diachi = new System.Windows.Forms.TextBox();
            this.txt_email = new System.Windows.Forms.TextBox();
            this.txt_socc = new System.Windows.Forms.TextBox();
            this.txt_sdt = new System.Windows.Forms.TextBox();
            this.txt_ma = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_pdf)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_csv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_locten)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_timkiem)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_lammoi)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SteelBlue;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1700, 90);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label2.Location = new System.Drawing.Point(44, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(783, 33);
            this.label2.TabIndex = 1;
            this.label2.Text = "Quản lý dữ liệu cá nhân khách hàng";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(41, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Quản lý khách hàng ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(0, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(1700, 31);
            this.label3.TabIndex = 1;
            this.label3.Text = "Dữ liệu khách hàng";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lsv_khachhang
            // 
            this.lsv_khachhang.BackColor = System.Drawing.Color.LightGray;
            this.lsv_khachhang.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6});
            this.lsv_khachhang.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lsv_khachhang.FullRowSelect = true;
            this.lsv_khachhang.GridLines = true;
            this.lsv_khachhang.HideSelection = false;
            this.lsv_khachhang.Location = new System.Drawing.Point(78, 140);
            this.lsv_khachhang.Name = "lsv_khachhang";
            this.lsv_khachhang.Size = new System.Drawing.Size(1573, 409);
            this.lsv_khachhang.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.lsv_khachhang.TabIndex = 2;
            this.lsv_khachhang.UseCompatibleStateImageBehavior = false;
            this.lsv_khachhang.View = System.Windows.Forms.View.Details;
            this.lsv_khachhang.SelectedIndexChanged += new System.EventHandler(this.lsv_khachhang_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Mã khách hàng";
            this.columnHeader1.Width = 140;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Tên khách hàng";
            this.columnHeader2.Width = 180;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Số điện thoại";
            this.columnHeader3.Width = 160;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Số căn cước công dân";
            this.columnHeader4.Width = 190;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Email";
            this.columnHeader5.Width = 220;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Địa chỉ";
            this.columnHeader6.Width = 280;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.AliceBlue;
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.pic_pdf);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.txt_locten);
            this.panel2.Controls.Add(this.txt_timkiem);
            this.panel2.Controls.Add(this.pic_csv);
            this.panel2.Controls.Add(this.pic_locten);
            this.panel2.Controls.Add(this.pic_timkiem);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 18);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(647, 235);
            this.panel2.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(14, 163);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(408, 52);
            this.label6.TabIndex = 9;
            this.label6.Text = "Xuất danh sách khách hàng";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pic_pdf
            // 
            this.pic_pdf.Image = ((System.Drawing.Image)(resources.GetObject("pic_pdf.Image")));
            this.pic_pdf.Location = new System.Drawing.Point(555, 146);
            this.pic_pdf.Name = "pic_pdf";
            this.pic_pdf.Size = new System.Drawing.Size(72, 76);
            this.pic_pdf.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pic_pdf.TabIndex = 8;
            this.pic_pdf.TabStop = false;
            this.pic_pdf.Click += new System.EventHandler(this.pictureBox4_Click);
            this.pic_pdf.MouseEnter += new System.EventHandler(this.pic_pdf_MouseEnter);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(82, 97);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 34);
            this.label5.TabIndex = 7;
            this.label5.Text = "Lọc tên :";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(82, 42);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 34);
            this.label4.TabIndex = 6;
            this.label4.Text = "Cccd :";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_locten
            // 
            this.txt_locten.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_locten.Location = new System.Drawing.Point(195, 97);
            this.txt_locten.Name = "txt_locten";
            this.txt_locten.Size = new System.Drawing.Size(432, 34);
            this.txt_locten.TabIndex = 4;
            // 
            // txt_timkiem
            // 
            this.txt_timkiem.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_timkiem.Location = new System.Drawing.Point(195, 42);
            this.txt_timkiem.Name = "txt_timkiem";
            this.txt_timkiem.Size = new System.Drawing.Size(432, 34);
            this.txt_timkiem.TabIndex = 3;
            // 
            // pic_csv
            // 
            this.pic_csv.Image = ((System.Drawing.Image)(resources.GetObject("pic_csv.Image")));
            this.pic_csv.Location = new System.Drawing.Point(447, 146);
            this.pic_csv.Name = "pic_csv";
            this.pic_csv.Size = new System.Drawing.Size(74, 76);
            this.pic_csv.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pic_csv.TabIndex = 2;
            this.pic_csv.TabStop = false;
            this.pic_csv.Click += new System.EventHandler(this.pictureBox3_Click);
            this.pic_csv.MouseEnter += new System.EventHandler(this.pic_csv_MouseEnter);
            // 
            // pic_locten
            // 
            this.pic_locten.Image = ((System.Drawing.Image)(resources.GetObject("pic_locten.Image")));
            this.pic_locten.Location = new System.Drawing.Point(14, 82);
            this.pic_locten.Name = "pic_locten";
            this.pic_locten.Size = new System.Drawing.Size(62, 49);
            this.pic_locten.TabIndex = 1;
            this.pic_locten.TabStop = false;
            this.pic_locten.Click += new System.EventHandler(this.pic_locten_Click);
            this.pic_locten.MouseEnter += new System.EventHandler(this.pic_locten_MouseEnter);
            // 
            // pic_timkiem
            // 
            this.pic_timkiem.Image = ((System.Drawing.Image)(resources.GetObject("pic_timkiem.Image")));
            this.pic_timkiem.Location = new System.Drawing.Point(14, 22);
            this.pic_timkiem.Name = "pic_timkiem";
            this.pic_timkiem.Size = new System.Drawing.Size(62, 54);
            this.pic_timkiem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_timkiem.TabIndex = 0;
            this.pic_timkiem.TabStop = false;
            this.pic_timkiem.Click += new System.EventHandler(this.pic_timkiem_Click);
            this.pic_timkiem.MouseEnter += new System.EventHandler(this.pictureBox1_MouseEnter);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Location = new System.Drawing.Point(78, 564);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(653, 256);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chức năng";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel3);
            this.groupBox2.Location = new System.Drawing.Point(750, 564);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(901, 256);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Thông tin";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.AliceBlue;
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.pic_lammoi);
            this.panel3.Controls.Add(this.txt_diachi);
            this.panel3.Controls.Add(this.txt_email);
            this.panel3.Controls.Add(this.txt_socc);
            this.panel3.Controls.Add(this.txt_sdt);
            this.panel3.Controls.Add(this.txt_ma);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label10);
            this.panel3.Controls.Add(this.label9);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(3, 18);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(895, 235);
            this.panel3.TabIndex = 0;
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(527, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(261, 64);
            this.label8.TabIndex = 14;
            this.label8.Text = "Làm mới dữ liệu";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // pic_lammoi
            // 
            this.pic_lammoi.Image = ((System.Drawing.Image)(resources.GetObject("pic_lammoi.Image")));
            this.pic_lammoi.Location = new System.Drawing.Point(794, 158);
            this.pic_lammoi.Name = "pic_lammoi";
            this.pic_lammoi.Size = new System.Drawing.Size(64, 64);
            this.pic_lammoi.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.pic_lammoi.TabIndex = 13;
            this.pic_lammoi.TabStop = false;
            this.pic_lammoi.Click += new System.EventHandler(this.pic_lammoi_Click);
            this.pic_lammoi.MouseEnter += new System.EventHandler(this.pic_lammoi_MouseEnter);
            // 
            // txt_diachi
            // 
            this.txt_diachi.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_diachi.Location = new System.Drawing.Point(538, 85);
            this.txt_diachi.Name = "txt_diachi";
            this.txt_diachi.ReadOnly = true;
            this.txt_diachi.Size = new System.Drawing.Size(320, 34);
            this.txt_diachi.TabIndex = 11;
            // 
            // txt_email
            // 
            this.txt_email.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_email.Location = new System.Drawing.Point(538, 33);
            this.txt_email.Name = "txt_email";
            this.txt_email.ReadOnly = true;
            this.txt_email.Size = new System.Drawing.Size(320, 34);
            this.txt_email.TabIndex = 10;
            // 
            // txt_socc
            // 
            this.txt_socc.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_socc.Location = new System.Drawing.Point(227, 148);
            this.txt_socc.Name = "txt_socc";
            this.txt_socc.ReadOnly = true;
            this.txt_socc.Size = new System.Drawing.Size(195, 34);
            this.txt_socc.TabIndex = 9;
            // 
            // txt_sdt
            // 
            this.txt_sdt.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_sdt.Location = new System.Drawing.Point(227, 85);
            this.txt_sdt.Name = "txt_sdt";
            this.txt_sdt.ReadOnly = true;
            this.txt_sdt.Size = new System.Drawing.Size(195, 34);
            this.txt_sdt.TabIndex = 8;
            // 
            // txt_ma
            // 
            this.txt_ma.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_ma.Location = new System.Drawing.Point(227, 30);
            this.txt_ma.Name = "txt_ma";
            this.txt_ma.ReadOnly = true;
            this.txt_ma.Size = new System.Drawing.Size(195, 34);
            this.txt_ma.TabIndex = 6;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(428, 82);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(128, 37);
            this.label12.TabIndex = 5;
            this.label12.Text = "Địa chỉ :";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(21, 144);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(175, 37);
            this.label11.TabIndex = 4;
            this.label11.Text = "Số căn cước :";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(428, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(120, 37);
            this.label10.TabIndex = 3;
            this.label10.Text = "Email :";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(21, 16);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(199, 37);
            this.label9.TabIndex = 2;
            this.label9.Text = "Mã khách hàng";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(21, 82);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(186, 37);
            this.label7.TabIndex = 0;
            this.label7.Text = "Số điện thoại :";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form_Quanlykhachhang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1700, 858);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lsv_khachhang);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Name = "Form_Quanlykhachhang";
            this.Text = "Form_QuanLykhachhang";
            this.Load += new System.EventHandler(this.Form_Quanlykhachhang_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_pdf)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_csv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_locten)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_timkiem)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_lammoi)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListView lsv_khachhang;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_locten;
        private System.Windows.Forms.TextBox txt_timkiem;
        private System.Windows.Forms.PictureBox pic_csv;
        private System.Windows.Forms.PictureBox pic_locten;
        private System.Windows.Forms.PictureBox pic_timkiem;
        private System.Windows.Forms.PictureBox pic_pdf;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txt_diachi;
        private System.Windows.Forms.TextBox txt_email;
        private System.Windows.Forms.TextBox txt_socc;
        private System.Windows.Forms.TextBox txt_sdt;
        private System.Windows.Forms.TextBox txt_ma;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.PictureBox pic_lammoi;
    }
}