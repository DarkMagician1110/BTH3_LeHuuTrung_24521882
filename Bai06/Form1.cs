using System;
using System.Windows.Forms;

namespace Bai06._2
{
    public partial class Form1 : Form
    {
        private double memory = 0;          // Bộ nhớ máy tính
        private double result = 0;          // Kết quả tạm
        private string operation = "";      // Phép toán hiện tại
        private bool isNewEntry = true;     // Kiểm tra có phải nhập số mới

        public Form1()
        {
            InitializeComponent();
            // Gán sự kiện cho tất cả nút số
            btnZero.Click += Number_Click;
            btnOne.Click += Number_Click;
            btnTwo.Click += Number_Click;
            btnThree.Click += Number_Click;
            btnFour.Click += Number_Click;
            btnFive.Click += Number_Click;
            btnSix.Click += Number_Click;
            btnSeven.Click += Number_Click;
            btnEight.Click += Number_Click;
            btnNine.Click += Number_Click;

            // Các nút phép toán
            btnPlus.Click += Operator_Click;
            btnSub.Click += Operator_Click;
            btnMultipy.Click += Operator_Click;
            btnDivide.Click += Operator_Click;

            btnEqual.Click += BtnEqual_Click;
            btnDot.Click += BtnDot_Click;
            btnPlusOrSub.Click += BtnPlusOrSub_Click;
            btnC.Click += BtnC_Click;
            btnCE.Click += BtnCE_Click;
            btnBack.Click += BtnBack_Click;

            // Các nút đặc biệt
            btnSQRT.Click += BtnSQRT_Click;
            btnPercent.Click += BtnPercent_Click;
            btnFrac.Click += BtnFrac_Click;

            // Nút bộ nhớ
            btnMC.Click += BtnMC_Click;
            btnMR.Click += BtnMR_Click;
            btnMS.Click += BtnMS_Click;
            btnMPlus.Click += BtnMPlus_Click;
        }

        private void Number_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (isNewEntry)
            {
                txtDisplay.Text = btn.Text;
                isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += btn.Text;
            }
        }

        private void BtnDot_Click(object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
                isNewEntry = false;
            }
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (!double.TryParse(txtDisplay.Text, out double current))
                return;

            if (!string.IsNullOrEmpty(operation))
            {
                Compute();
            }
            else
            {
                result = current;
            }

            operation = btn.Text;
            isNewEntry = true;
        }

        private void BtnEqual_Click(object sender, EventArgs e)
        {
            Compute();
            operation = "";
            isNewEntry = true;
        }

        private void Compute()
        {
            if (!double.TryParse(txtDisplay.Text, out double current))
                return;

            switch (operation)
            {
                case "+": result += current; break;
                case "-": result -= current; break;
                case "*": result *= current; break;
                case "/":
                    if (current != 0) result /= current;
                    else MessageBox.Show("Cannot divide by zero");
                    break;
            }

            txtDisplay.Text = result.ToString();
        }

        private void BtnPlusOrSub_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                val = -val;
                txtDisplay.Text = val.ToString();
            }
        }

        private void BtnC_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            result = 0;
            operation = "";
            isNewEntry = true;
            lblHistory.Text = "";
        }

        private void BtnCE_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            isNewEntry = true;
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 0)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
                if (txtDisplay.Text == "")
                    txtDisplay.Text = "0";
            }
        }

        private void BtnSQRT_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                if (val >= 0)
                {
                    val = Math.Sqrt(val);
                    txtDisplay.Text = val.ToString();
                }
                else
                {
                    MessageBox.Show("Invalid input");
                }
            }
        }

        private void BtnPercent_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                val = val / 100;
                txtDisplay.Text = val.ToString();
            }
        }

        private void BtnFrac_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
            {
                if (val != 0)
                    txtDisplay.Text = (1 / val).ToString();
                else
                    MessageBox.Show("Cannot divide by zero");
            }
        }

        // Memory functions
        private void BtnMC_Click(object sender, EventArgs e) => memory = 0;
        private void BtnMR_Click(object sender, EventArgs e) => txtDisplay.Text = memory.ToString();
        private void BtnMS_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
                memory = val;
        }
        private void BtnMPlus_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtDisplay.Text, out double val))
                memory += val;
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ví dụ: Menu chưa làm gì, bạn có thể thêm About hoặc Exit
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Nhấn vào label lịch sử, chưa làm gì
        }
        private void button14_Click(object sender, EventArgs e)
        {
            // Nút chưa được định nghĩa, bạn có thể thêm chức năng nếu cần
        }

        private void quitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to quit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string helpText =
                "HƯỚNG DẪN SỬ DỤNG MÁY TÍNH\n\n" +
                "Các nút bộ nhớ:\n" +
                " - MC: Xóa giá trị trong bộ nhớ.\n" +
                " - MR: Gọi lại giá trị đang lưu trong bộ nhớ.\n" +
                " - MS: Lưu giá trị hiện tại vào bộ nhớ (ghi đè giá trị cũ).\n" +
                " - M+: Cộng giá trị hiện tại vào bộ nhớ.\n" +
                " - 1/x: Lấy 1 chia cho số hiện tại.\n" +
                " - BackSpace: Quay lại giá trị lúc trước.\n" 
               ;
            MessageBox.Show(
                helpText,
                "Hướng dẫn sử dụng",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
