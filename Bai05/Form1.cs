using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtNum1.Text);
            double b = double.Parse(txtNum2.Text);
            double result = a + b;
            lblOutput.Text = result.ToString();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtNum1.Text);
            double b = double.Parse(txtNum2.Text);
            double result = a - b;
            lblOutput.Text = result.ToString();
        }

        private void btnMultiple_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtNum1.Text);
            double b = double.Parse(txtNum2.Text);
            double result = a * b;
            lblOutput.Text = result.ToString();
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            double a = double.Parse(txtNum1.Text);
            double b = double.Parse(txtNum2.Text);
            if(b == 0)
            {
                DialogResult rs = MessageBox.Show(
                    "Cannot divide by zero",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            double result = a / b;
            lblOutput.Text = result.ToString();
        }

        private void Calculator_Load(object sender, EventArgs e)
        {

        }
    }
}
