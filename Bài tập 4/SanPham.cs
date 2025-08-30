using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_tập_4
{
    internal class SanPham
    {
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string LoaiSanPham { get; set; }
        public DateTime NgaySanXuat { get; set; }

        public SanPham() 
        {
            MaSanPham = "";
            TenSanPham = "";
            LoaiSanPham = "";
            NgaySanXuat = DateTime.Now;
        }

        public int NamHetHan()
        {
            var ngayHetHan = NgaySanXuat.Year +3;
            return ngayHetHan;
        }
        public void HienThi()
        {
            Console.WriteLine("Mã sản phẩm: " + MaSanPham);
            Console.WriteLine("Tên sản phẩm: " + TenSanPham);
            Console.WriteLine("Loại sản phẩm: " + LoaiSanPham);
            Console.WriteLine("Ngày sản xuất: " + NgaySanXuat.ToShortDateString());
            Console.WriteLine("Năm hết hạn: " + NamHetHan() + " ngày");
        }
    }
}
