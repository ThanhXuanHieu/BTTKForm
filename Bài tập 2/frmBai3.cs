using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_tập_2
{
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnNoi_Click(object sender, EventArgs e)
        {
            string ho = txtHo.Text;
            string ten = txtTen.Text;
            string s = ho + " " + ten;
            lblTenNoi.Text = s;
        }

        private void btnGiaiThua_Click(object sender, EventArgs e)
        {
            int gt = int.Parse(txtSoGT.Text);
            long kq = NoiVaGiaiThua.GiaiThua(gt);
            lblKetQua.Text = kq.ToString();
        }
    }
}
