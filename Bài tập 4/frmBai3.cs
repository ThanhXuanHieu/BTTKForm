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
    public partial class frmBai3 : Form
    {
        public frmBai3()
        {
            InitializeComponent();
        }

        private static int TimUCLN(int a, int b)
        {
            while (a != b)
            {
                if (a > b)
                    a -= b;
                else
                    b -= a;
            }
            return a;
            
        }
        private void btnTimUSCLN_Click_1(object sender, EventArgs e)
        {
            int a = int.Parse(txtSoA.Text);
            int b = int.Parse(txtSoB.Text);
            int ucln = TimUCLN(a, b);
            lblUCLN.Text = "" + ucln;
        }

        private void btnChao_Click_1(object sender, EventArgs e)
        {
            if (rdNam.Checked)
            {
                lblChao.Text = ("Chào Ông " + txtHoTen.Text);
            }
            else
            {
                lblChao.Text = ("Chào Bà " + txtHoTen.Text);
            }
        }
    }
}
