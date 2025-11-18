using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai7
{
    public partial class Form1 : Form
    {
        int[] trangThai = new int[15];

        public Form1()
        {
            InitializeComponent();
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int vitri = int.Parse(btn.Text) - 1;

            if (trangThai[vitri] == 1)
            {
                MessageBox.Show("Ghế này đã được bán!");
                return;
            }

            if (trangThai[vitri] == 2)
            {
                trangThai[vitri] = 0;
                btn.BackColor = Color.White;
                return;
            }

            trangThai[vitri] = 2;
            btn.BackColor = Color.Blue;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            int tongTien = 0;

            for (int i = 0; i < 15; i++)
            {
                if (trangThai[i] == 2)
                {
                    trangThai[i] = 1;

                    Button btn = panel1.Controls["btn" + (i + 1)] as Button;
                    btn.BackColor = Color.Yellow;

                    if (i < 5) tongTien += 5000;
                    else if (i < 10) tongTien += 6500;
                    else tongTien += 8000;
                }
            }
            tbTongTien.Text = tongTien.ToString();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < 15; i++)
            {
                if (trangThai[i] == 2)
                {
                    trangThai[i] = 0;
                    Button btn = panel1.Controls["btn" + (i + 1)] as Button;
                    btn.BackColor = Color.White;
                }
            }

            tbTongTien.Text = "0";
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                                   "Bạn có chắc muốn kết thúc chương trình?",
                                   "Xác nhận",
                                   MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question
                               );

            if (r == DialogResult.Yes)
                this.Close();
        }
    }
}
