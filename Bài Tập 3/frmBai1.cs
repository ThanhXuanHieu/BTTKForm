using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_Tập_3
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            NhanVien nhanVien = new NhanVien("NV01", "Nguyễn Văn A", new DateTime(1990, 1, 1), 2.5, 0.5);
            lboHienThi.Items.Add($"Mã NV: {nhanVien.MaNV}");
            lboHienThi.Items.Add($"Họ Tên: {nhanVien.HoTen}");
            lboHienThi.Items.Add($"Ngày Sinh: {nhanVien.NgaySinh.ToShortDateString()}");
            lboHienThi.Items.Add($"Hệ Số Lương: {nhanVien.HeSoLuong}");
            lboHienThi.Items.Add($"Hệ Số Phụ Cấp: {nhanVien.HeSoPhuCap}");
            lboHienThi.Items.Add($"Tổng Lương: {nhanVien.TongLuong()}");

        }
    }
}
