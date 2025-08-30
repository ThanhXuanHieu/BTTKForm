using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_tập_2
{
    internal class ThietBi
    {
        public string MaThietBi { get; set; }
        public string TenThietBi { get; set; }
        public string NuocSanXuat { get; set; }
        public double DonGia { get; set; }
        public int SoLuong { get; set; }

        public ThietBi()
        {
            
        }
        public ThietBi(string ma, string ten, string nuoc, int donGia, int soLuong)
        {
            MaThietBi = ma;
            TenThietBi = ten;
            NuocSanXuat = nuoc;
            DonGia = donGia;
            SoLuong = soLuong;
        }
        public string HienThi()
        {
            return string.Format("{0}, {1}, {2}, {3}, {4}", MaThietBi, TenThietBi, NuocSanXuat, SoLuong, DonGia);
        }
    }
}
