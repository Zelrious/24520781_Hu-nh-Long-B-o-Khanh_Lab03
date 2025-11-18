using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool TryGetNumbers(out double a, out double b)
        {
            bool okA = double.TryParse(textBox1.Text, out a);
            bool okB = double.TryParse(textBox2.Text, out b);

            if (!okA || !okB)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBox3.Text = (a + b).ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBox3.Text = (a - b).ToString();
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
                textBox3.Text = (a * b).ToString();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            if (TryGetNumbers(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                textBox3.Text = (a / b).ToString();
            }
        }
    }
}
