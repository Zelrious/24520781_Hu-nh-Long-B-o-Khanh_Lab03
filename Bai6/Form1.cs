using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai6
{
    public partial class Form1 : Form
    {
        double memory = 0;
        double result = 0;
        string operation = "";
        bool isOperationPressed = false;

        public Form1()
        {
            InitializeComponent();
        }
        private void Number_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "0") || isOperationPressed)
                textBox1.Clear();

            isOperationPressed = false;
            Button b = (Button)sender;
            textBox1.Text += b.Text;
        }
        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operation = b.Text;
            result = double.Parse(textBox1.Text);
            isOperationPressed = true;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
                textBox1.Text += ".";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            double second = double.Parse(textBox1.Text);
            switch (operation)
            {
                case "+": textBox1.Text = (result + second).ToString(); break;
                case "-": textBox1.Text = (result - second).ToString(); break;
                case "*": textBox1.Text = (result * second).ToString(); break;
                case "/":
                    if (second != 0)
                        textBox1.Text = (result / second).ToString();
                    else
                        textBox1.Text = "Lỗi chia 0";
                    break;
            }
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            result = 0;
            operation = "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            if (textBox1.Text == "")
                textBox1.Text = "0";
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = Math.Sqrt(val).ToString();
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = (val / 100).ToString();
        }

        private void btnReciprocal_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            if (val != 0)
                textBox1.Text = (1 / val).ToString();
            else
                textBox1.Text = "Lỗi chia 0";
        }

        private void btnNegate_Click(object sender, EventArgs e)
        {
            double val = double.Parse(textBox1.Text);
            textBox1.Text = (-val).ToString();
        }

        private void btnMC_Click(object sender, EventArgs e)
        {
            memory = 0;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            textBox1.Text = memory.ToString();
        }

        private void btnMS_Click(object sender, EventArgs e)
        {
            memory = double.Parse(textBox1.Text);
        }

        private void btnMPlus_Click(object sender, EventArgs e)
        {
            memory += double.Parse(textBox1.Text);
        }
    }
}
