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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnKiemTra_Click(object sender, EventArgs e)
        {
            TachvaThuTu.ThuTu(int.Parse(txtSoA.Text), int.Parse(txtSoB.Text));
            lblKiemTra.Text = (TachvaThuTu.ThuTu(int.Parse(txtSoA.Text), int.Parse(txtSoB.Text)) ? "Đúng" : "Sai");
        }
        private void btnTachChu_Click(object sender, EventArgs e)
        {
            string ho, ten;
            TachvaThuTu.TachChuoi(txtHoTen.Text, out ho, out ten);
            lblHo.Text = ho;
            lblTen.Text = ten;
        }
    }
}
