using System;
using System.Windows.Forms;

namespace Bai9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (lstMonHoc.SelectedItem == null)
                return;

            string mh = lstMonHoc.SelectedItem.ToString();
            lstDaChon.Items.Add(mh);
            lstMonHoc.Items.Remove(mh);
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstDaChon.SelectedItem == null)
                return;

            string mh = lstDaChon.SelectedItem.ToString();
            lstMonHoc.Items.Add(mh);
            lstDaChon.Items.Remove(mh);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMSSV.Text.Trim() == "" ||
                txtHoTen.Text.Trim() == "" ||
                cboChuyenNganh.SelectedIndex < 0 ||
                lstDaChon.Items.Count == 0 ||
                (!ckNam.Checked && !ckNu.Checked))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ckNam.Checked && ckNu.Checked)
            {
                MessageBox.Show("Chỉ được chọn một giới tính!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string mssv = txtMSSV.Text.Trim();
            string gioiTinh = ckNam.Checked ? "Nam" : "Nữ";

            string dsMon = "";
            foreach (var item in lstDaChon.Items)
                dsMon += item + ", ";
            dsMon = dsMon.TrimEnd(',', ' ');

            foreach (ListViewItem row in lvSinhVien.Items)
            {
                if (row.SubItems[1].Text == mssv)
                {
                    row.SubItems[2].Text = txtHoTen.Text;
                    row.SubItems[3].Text = cboChuyenNganh.Text;
                    row.SubItems[4].Text = gioiTinh;
                    row.SubItems[5].Text = lstDaChon.Items.Count.ToString();

                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo");
                    return;
                }
            }

            int stt = lvSinhVien.Items.Count + 1;
            ListViewItem lvi = new ListViewItem(stt.ToString());
            lvi.SubItems.Add(mssv);
            lvi.SubItems.Add(txtHoTen.Text);
            lvi.SubItems.Add(cboChuyenNganh.Text);
            lvi.SubItems.Add(gioiTinh);
            lvi.SubItems.Add(lstDaChon.Items.Count.ToString());

            lvSinhVien.Items.Add(lvi);

            MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtMSSV.Clear();
            txtHoTen.Clear();
            cboChuyenNganh.SelectedIndex = -1;
            ckNam.Checked = false;
            ckNu.Checked = false;

            foreach (var item in lstDaChon.Items)
                lstMonHoc.Items.Add(item);

            lstDaChon.Items.Clear();
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count == 0)
                return;

            ListViewItem item = lvSinhVien.SelectedItems[0];

            txtMSSV.Text = item.SubItems[1].Text;
            txtHoTen.Text = item.SubItems[2].Text;
            cboChuyenNganh.Text = item.SubItems[3].Text;

            string gt = item.SubItems[4].Text;
            ckNam.Checked = gt == "Nam";
            ckNu.Checked = gt == "Nữ";
        }
    }
}
