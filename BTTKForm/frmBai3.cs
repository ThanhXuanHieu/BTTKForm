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
    public partial class frmBai3 : Form
    {
        List<string> listTuMoi = new List<string>();
        public frmBai3()
        {
            InitializeComponent();
        }

        private void btnThemTuMoi_Click(object sender, EventArgs e)
        {
            var tuMoi = txtTuMoi.Text;
            var nghiaCuaTu = txtNghiaCuaTu.Text;
            listBox1.Items.Add(tuMoi);
            listTuMoi.Add(nghiaCuaTu);

            txtTuMoi.Clear();
            txtNghiaCuaTu.Clear();

            listBox1.SelectedIndex = listBox1.Items.Count - 1;
            txtNghia.Text = nghiaCuaTu;
        }

       

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var stt = listBox1.SelectedIndex;
            txtNghia.Text = listTuMoi[stt];
        }

        
    }
}
