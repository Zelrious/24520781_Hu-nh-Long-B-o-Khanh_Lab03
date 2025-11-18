using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LogEvent(string eventName)
        {
            string logEntry = $"[{DateTime.Now:HH:mm:ss.fff}] - Sự kiện: {eventName}{Environment.NewLine}";
            lboxResult.Items.Add(logEntry);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LogEvent("Load: ");
        }

        private void Form1_Activated(object sender, EventArgs e)
        {
            LogEvent("Activated: ");
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            LogEvent("Show: ");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LogEvent("Click: 'Mở Modal Form'");

            using (Form modalForm = new Form())
            {
                modalForm.Text = "Child Modal Form";
                modalForm.Size = new Size(300, 150);
                modalForm.StartPosition = FormStartPosition.CenterParent;
                modalForm.ShowInTaskbar = false;

                Label lbl = new Label
                {
                    Text = "Đóng form này để quay lại Form chính.",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                modalForm.Controls.Add(lbl);

                LogEvent("Chuẩn bị gọi ShowDialog()...");

                modalForm.ShowDialog(this);

                LogEvent("ShowDialog().");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LogEvent("Form Closing: ");
            DialogResult result = MessageBox.Show
                (
                "Bạn có chắc muốn thoát không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
