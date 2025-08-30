using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_tập_4
{
    public partial class frmBai1 : Form
    {
        public frmBai1()
        {
            InitializeComponent();
        }

        private void frmBai1_Load(object sender, EventArgs e)
        {
            SanPham sp = new SanPham();
            sp.MaSanPham = "SP01";
            sp.TenSanPham = "Sữa hộp";
            sp.LoaiSanPham = "Thực phẩm";
            sp.NgaySanXuat = new DateTime(2023, 5, 10);

            lboSanPham.Items.Add("Mã SP: " + sp.MaSanPham);
            lboSanPham.Items.Add("Tên SP: " + sp.TenSanPham);
            lboSanPham.Items.Add("Loại SP: " + sp.LoaiSanPham);
            lboSanPham.Items.Add("Ngày SX: " + sp.NgaySanXuat.ToShortDateString());
            lboSanPham.Items.Add("Năm hết hạn: " + sp.NamHetHan());
        }
    }
}
