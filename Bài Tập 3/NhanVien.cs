using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bài_Tập_3
{
    internal class NhanVien
    {
        public string MaNV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public double HeSoLuong { get; set; }
        public double HeSoPhuCap { get; set; }

        // Hàm khởi tạo có tham số
        public NhanVien(string ma, string ten, DateTime ngaySinh, double hsl, double hspc)
        {
            MaNV = ma;
            HoTen = ten;
            NgaySinh = ngaySinh;
            HeSoLuong = hsl;
            HeSoPhuCap = hspc;
        }

        public NhanVien()
        {

        }
        public double TongLuong()
        {
            return (HeSoLuong + HeSoPhuCap) * 1150000;
        }
        public void HienThi()
        {
            Console.WriteLine($"Mã NV: {MaNV}, Họ Tên: {HoTen}, Ngày Sinh: {NgaySinh}, Hệ Số Lương: {HeSoLuong}, Hệ Số Phụ Cấp: {HeSoPhuCap}, Tổng Lương: {TongLuong()}");
        }
    }
}
