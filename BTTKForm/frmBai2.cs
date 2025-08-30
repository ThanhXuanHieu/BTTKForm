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
    public partial class frmBai2 : Form
    {
        public frmBai2()
        {
            InitializeComponent();
        }

        private void btnChonHang_Click(object sender, EventArgs e)
        {
            var selectedItem = l.SelectedItem;
            if (selectedItem != null)
            {
                listBox2.Items.Add(selectedItem);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mặt hàng từ danh sách.");
            }
        }

        private void btnBoHang_Click(object sender, EventArgs e)
        {
            var selectedItem = listBox2.SelectedItem;
            if (selectedItem != null)
            {
                listBox2.Items.Remove(selectedItem);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một mặt hàng để bỏ.");
            }
        }

        private void btnTinhTien_Click(object sender, EventArgs e)
        {
            int soTien = 0;
            foreach (var item in listBox2.Items)
            {
                string itemString = item.ToString();
                if (itemString.Contains("Chuột"))
                {
                    soTien += 100000;
                }
                else if (itemString.Contains("Bàn phím"))
                {
                    soTien += 150000;
                }
                else if (itemString.Contains("USB Kingman"))
                {
                    soTien += 200000;
                }
                else if (itemString.Contains("Máy in"))
                {
                    soTien += 2000000;
                }
                lblSoTien.Text = soTien.ToString();
            }
           
        }
    }
}
