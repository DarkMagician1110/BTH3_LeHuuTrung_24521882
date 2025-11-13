using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai08
{
    public partial class QUANLITHONGTINTK : Form
    {
        public QUANLITHONGTINTK()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void TinhTongTien()
        {
            double tongTien = 0;
            foreach (ListViewItem item in listView1.Items)
            {
                if (double.TryParse(item.SubItems[4].Text, out double soTien))
                {
                    tongTien += soTien;
                }
            }
            lblTongTien.Text = tongTien.ToString("N2");
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtDiaChiKH.Text == "" || txtTenKH.Text == "" || txtSoTien.Text == "" || txtSTK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!double.TryParse(txtSoTien.Text, out double soTien))
            {
                MessageBox.Show("Số tiền phải là một số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem tonTai = null;
            foreach (ListViewItem item in listView1.Items)
            {
                if (item.SubItems[1].Text == txtSTK.Text)
                {
                    tonTai = item;
                    break;
                }
            }
            if (tonTai != null)
            {
                tonTai.SubItems[2].Text = txtTenKH.Text;
                tonTai.SubItems[3].Text = txtDiaChiKH.Text;
                tonTai.SubItems[4].Text = txtSoTien.Text;
                MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                string stt = (listView1.Items.Count + 1).ToString();
                string[] row = { stt, txtSTK.Text, txtTenKH.Text, txtDiaChiKH.Text, txtSoTien.Text };
                listView1.Items.Add(new ListViewItem(row));
                MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            TinhTongTien();
        }

        private void dgvQuanLi_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 1)
            {
                ListViewItem item = listView1.SelectedItems[0];
                txtSTK.Text = item.SubItems[1].Text;
                txtTenKH.Text = item.SubItems[2].Text;
                txtDiaChiKH.Text = item.SubItems[3].Text;
                txtSoTien.Text = item.SubItems[4].Text;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Bắt buộc để hiển thị cột
            listView1.View = View.Details;

            // Hiển thị dạng bảng đẹp hơn
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HideSelection = false;

            // Thêm các cột
            listView1.Columns.Add("STT", 80);
            listView1.Columns.Add("Mã KH", 100);
            listView1.Columns.Add("Tên Khách Hàng", 200);
            listView1.Columns.Add("Địa Chỉ", 150);
            listView1.Columns.Add("Số Tiền", 100);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtSTK.Text == null)
            {
                MessageBox.Show("Vui lòng nhập Mã Tài Khoản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ListViewItem tonTai = null;
            foreach (ListViewItem item in listView1.Items)
            {
                if (item.SubItems[1].Text == txtSTK.Text)
                {
                    tonTai = item;
                    break;
                }
            }
            if (tonTai == null)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tài khoản này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                listView1.Items.Remove(tonTai);
                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TinhTongTien();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (result == DialogResult.Yes) Close();
        }
    }
}

