using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTKForm
{
    public partial class frmBai4 : Form
    {
        public frmBai4()
        {
            InitializeComponent();
        }

       

        private void btnTimSo_Click(object sender, EventArgs e)
        {
            var soCanTim = int.Parse(txtNhapSo.Text);
            foreach (int so in listBox1.Items)
            {
                if (so == soCanTim)
                {
                    lblKetQua.Text = "Tìm thấy số ";
                    break;
                }
                else
                {
                    lblKetQua.Text = ("Không tìm thấy số ");
                }
            }
            
        }

        private void frmBai4_Load(object sender, EventArgs e)
        {
            Random rnd = new Random();

            listBox1.Items.Clear();
            for (int i = 0; i < 10; i++)
            {
                listBox1.Items.Add(rnd.Next(0,101));
            }
        }

        
    }
}
