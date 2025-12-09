using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKhachSan_Tung.model
{
    public class DichVu
    {
        public int MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public int GiaDichVu { get; set; }
        public override string ToString()
        {
            return $"{TenDichVu} - {GiaDichVu}";
        }
    }
}
