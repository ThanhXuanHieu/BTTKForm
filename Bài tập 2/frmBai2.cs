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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnHienThi_Click(object sender, EventArgs e)
        {
            int a = int.Parse(txtSoThuNhat.Text);
            int b = int.Parse(txtSoThuHai.Text);
            if (rdCong.Checked)
            {
                lblKetQua.Text = (a + b).ToString();
            }
            if (rdTru.Checked)
            {
                lblKetQua.Text = (a - b).ToString();
            }
            if (rdNhan.Checked)
            {
                lblKetQua.Text = (a * b).ToString();
            }
            if (rdChia.Checked)
            {
                lblKetQua.Text = (a / b).ToString();
            }
        }
    }
}
