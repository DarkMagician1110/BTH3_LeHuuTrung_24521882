using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnTransRight_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                var item = listBox1.SelectedItem.ToString();
                if (!listBox2.Items.Contains(item))
                {
                    listBox2.Items.Add(item);
                }
                else
                {
                    MessageBox.Show("Môn học đã tồn tại trong danh sách!", "Thông báo");
                } 
                    
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học cần chuyển!", "Thông báo");
            }
        }

        private void btnTransLeft_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                var item = listBox2.SelectedItem.ToString();
                if (!listBox1.Items.Contains(item))
                {
                    listBox1.Items.Add(item);
                }
                listBox2.Items.Remove(item);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn môn học cần chuyển lại!", "Thông báo");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sinh viên!", "Thông báo");
                return;
            }
            string gioiTinh = chkMale.Checked ? "Nam" : (chkFemale.Checked ? "Nữ" : "Không rõ");
            int soMon = listBox2.Items.Count;
            dataGridView1.Rows.Add(
                txtMSSV.Text,
                txtHoTen.Text,
                cmbMajor.Text,
                gioiTinh,
                soMon
            );
            MessageBox.Show("Lưu thông tin thành công!", "Thông báo");
            txtMSSV.Clear();
            txtHoTen.Clear();
            chkMale.Checked = false;
            chkFemale.Checked = false;
            cmbMajor.SelectedIndex = -1;
            listBox1.Items.AddRange(listBox2.Items.Cast<object>().ToArray());
            listBox2.Items.Clear();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    dataGridView1.Rows.Remove(row);
                }
                MessageBox.Show("Đã xóa sinh viên được chọn!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!", "Thông báo");
            }
        }
    }
}
