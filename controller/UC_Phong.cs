using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyKhachSan_Tung.controller 
{
    public class UC_Phong_Custom : UserControl
    {
        public string MaPhong { get; private set; }
        public string TenPhong { get; private set; }
        public string TrangThai { get; private set; }
        public string TenKhach { get; private set; }

        public event EventHandler OnSelect;

        // init module 
        public UC_Phong_Custom()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.UserPaint |
                          ControlStyles.AllPaintingInWmPaint |
                          ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.ResizeRedraw, true);

            this.Size = new Size(140, 110); 
            this.BackColor = Color.Transparent; 
            this.Cursor = Cursors.Hand; 
        }

        // get data
        public void SetThongTin(string maPhong, string tenPhong, string trangThai, string tenKhach)
        {
            this.MaPhong = maPhong;
            this.TenPhong = tenPhong;
            this.TrangThai = trangThai;
            this.TenKhach = tenKhach;

            this.Invalidate(); 
        }

        // thảm khảo AI để thiết kế đẹp hơn từ phần này
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias; // khử răng cưa để tạo cảm giác mịn

            Color bgColor;
            Color textColor = Color.White;
            string statusText = "";

            string tt = TrangThai?.ToLower() ?? "";
            if (tt.Contains("trống") || tt == "sẵn sàng")
            {
                bgColor = Color.FromArgb(40, 167, 69); // Xanh lá (Bootstrap Success)
                statusText = "Sẵn sàng";
            }
            else if (tt.Contains("đang dọn dẹp") || tt.Contains("dọn dẹp"))
            {
                bgColor = Color.FromArgb(108, 117, 125); // Xám (Bootstrap Secondary)
                statusText = "Đang dọn dẹp";
            }
            else if (tt.Contains("đang ở"))
            {
                bgColor = Color.FromArgb(220, 53, 69); // Đỏ (Bootstrap Danger)
                statusText = TenKhach;
            }
            else if (tt.Contains("đặt trước"))
 {
                bgColor = Color.FromArgb(0, 123, 255); // Xanh dương (Bootstrap Primary)
    statusText = $"Đặt: {TenKhach}";
            }
   else //không biết ghi gì nên cho thêm case này
       {
     bgColor = Color.Gray;
     statusText = "Phòng không khả dụng";
      }

        // Vẽ hình chữ nhật bo tròn
            Rectangle rect = this.ClientRectangle;
            rect.Width--; rect.Height--; //thu nhỏ vài pixel

            using (GraphicsPath path = GetRoundedPath(rect, 10))
       using (SolidBrush brush = new SolidBrush(bgColor))
       using (Pen pen = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
            {
            g.FillPath(brush, path);
             g.DrawPath(pen, path);
            }

     Rectangle rectHeader = new Rectangle(0, 10, this.Width, 40);
            using (Font fHeader = new Font("Segoe UI", 16, FontStyle.Bold))
         using (SolidBrush bText = new SolidBrush(textColor))
 {
         StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
    g.DrawString(TenPhong, fHeader, bText, rectHeader, sf);
            }

 using (Pen pLine = new Pen(Color.FromArgb(80, 255, 255, 255), 1))
  {
    g.DrawLine(pLine, 10, 55, this.Width - 10, 55);
            }

            Rectangle rectFooter = new Rectangle(0, 60, this.Width, 40);
      using (Font fFooter = new Font("Segoe UI", 10, FontStyle.Regular))
       using (SolidBrush bText = new SolidBrush(textColor))
    {
          StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(statusText, fFooter, bText, rectFooter, sf);
       }
     }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left)
            {
                OnSelect?.Invoke(this, EventArgs.Empty);
            }
        }

        private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2F;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }


    private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // UC_Phong_Custom
            // 
            this.Name = "UC_Phong_Custom";
            this.ResumeLayout(false);

        }
    }
}