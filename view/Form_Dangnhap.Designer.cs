namespace QuanLyKhachSan_Tung.view
{
    partial class Form_Dangnhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Dangnhap));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.txt_taikhoan = new System.Windows.Forms.TextBox();
            this.txt_matkhau = new System.Windows.Forms.TextBox();
            this.linklbl_dangky = new System.Windows.Forms.LinkLabel();
            this.lbl_tieude = new System.Windows.Forms.Label();
            this.btn_truycap = new System.Windows.Forms.Button();
            this.pic_show = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_show)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(-6, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(868, 607);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(68, 254);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(58, 50);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(68, 335);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(58, 50);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // txt_taikhoan
            // 
            this.txt_taikhoan.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_taikhoan.Location = new System.Drawing.Point(154, 255);
            this.txt_taikhoan.Name = "txt_taikhoan";
            this.txt_taikhoan.Size = new System.Drawing.Size(590, 45);
            this.txt_taikhoan.TabIndex = 3;
            // 
            // txt_matkhau
            // 
            this.txt_matkhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_matkhau.Location = new System.Drawing.Point(154, 336);
            this.txt_matkhau.Name = "txt_matkhau";
            this.txt_matkhau.PasswordChar = '*';
            this.txt_matkhau.Size = new System.Drawing.Size(590, 45);
            this.txt_matkhau.TabIndex = 4;
            // 
            // linklbl_dangky
            // 
            this.linklbl_dangky.AutoSize = true;
            this.linklbl_dangky.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linklbl_dangky.Location = new System.Drawing.Point(150, 430);
            this.linklbl_dangky.Name = "linklbl_dangky";
            this.linklbl_dangky.Size = new System.Drawing.Size(262, 20);
            this.linklbl_dangky.TabIndex = 5;
            this.linklbl_dangky.TabStop = true;
            this.linklbl_dangky.Text = "Chưa có tài khoản ? Đăng ký ngay";
            this.linklbl_dangky.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklbl_dangky_LinkClicked);
            // 
            // lbl_tieude
            // 
            this.lbl_tieude.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(150)))), ((int)(((byte)(170)))));
            this.lbl_tieude.Font = new System.Drawing.Font("Constantia", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tieude.ForeColor = System.Drawing.SystemColors.Menu;
            this.lbl_tieude.Location = new System.Drawing.Point(304, 149);
            this.lbl_tieude.Name = "lbl_tieude";
            this.lbl_tieude.Size = new System.Drawing.Size(271, 67);
            this.lbl_tieude.TabIndex = 6;
            this.lbl_tieude.Text = "Đăng nhập";
            this.lbl_tieude.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_truycap
            // 
            this.btn_truycap.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_truycap.Font = new System.Drawing.Font("Microsoft YaHei UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_truycap.ForeColor = System.Drawing.Color.RoyalBlue;
            this.btn_truycap.Location = new System.Drawing.Point(523, 468);
            this.btn_truycap.Name = "btn_truycap";
            this.btn_truycap.Size = new System.Drawing.Size(221, 66);
            this.btn_truycap.TabIndex = 7;
            this.btn_truycap.Text = "Truy cập";
            this.btn_truycap.UseVisualStyleBackColor = false;
            this.btn_truycap.Click += new System.EventHandler(this.btn_truycap_Click);
            // 
            // pic_show
            // 
            this.pic_show.Image = ((System.Drawing.Image)(resources.GetObject("pic_show.Image")));
            this.pic_show.Location = new System.Drawing.Point(699, 391);
            this.pic_show.Name = "pic_show";
            this.pic_show.Size = new System.Drawing.Size(45, 24);
            this.pic_show.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pic_show.TabIndex = 8;
            this.pic_show.TabStop = false;
            this.pic_show.Click += new System.EventHandler(this.pic_show_Click);
            // 
            // Form_Dangnhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(856, 608);
            this.Controls.Add(this.pic_show);
            this.Controls.Add(this.btn_truycap);
            this.Controls.Add(this.lbl_tieude);
            this.Controls.Add(this.linklbl_dangky);
            this.Controls.Add(this.txt_matkhau);
            this.Controls.Add(this.txt_taikhoan);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form_Dangnhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form_Dangnhap";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form_Dangnhap_FormClosing);
            this.Load += new System.EventHandler(this.Form_Dangnhap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic_show)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.TextBox txt_taikhoan;
        private System.Windows.Forms.TextBox txt_matkhau;
        private System.Windows.Forms.LinkLabel linklbl_dangky;
        private System.Windows.Forms.Label lbl_tieude;
        private System.Windows.Forms.Button btn_truycap;
        private System.Windows.Forms.PictureBox pic_show;
    }
}