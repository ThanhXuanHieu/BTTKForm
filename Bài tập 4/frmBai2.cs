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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnXepLoai_Click(object sender, EventArgs e)
        {
            int dThucHanh = int.Parse(txtThucHanh.Text);
            int dLyThuyet = int.Parse(txtLyThuyet.Text);
            double dTB = (dThucHanh + dLyThuyet) / 2.0;
            if (dTB < 5)
                lblXepLoai.Text = "Yếu";
            else if (dTB < 6.5)
                lblXepLoai.Text = "Trung bình";
            else if (dTB < 8)
                lblXepLoai.Text = "Khá";
            else if (dTB < 9)
                lblXepLoai.Text = "Giỏi";
            else
                lblXepLoai.Text = "Xuất sắc";
        }
    }
}
