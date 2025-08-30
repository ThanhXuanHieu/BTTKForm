using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTWindowForm
{
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

       
    private void btnKetQua_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtSoA.Text);
            int b = int.Parse(txtSoB.Text);
            int c = int.Parse(txtSoC.Text);
            int kq = 0;
            if (rdTinhTong1N.Checked)
            {
                kq = TinhToan.TongDaySo(c);
            }
            else
            {
                TinhToan.CongHaiSo(a, b, ref kq);
            }
            lblKetQua.Text = kq.ToString();
        }
    }
}
