using System;
using System.Drawing;
using System.Windows.Forms;

namespace Bai07
{
    public partial class Form1 : Form
    {
        const double GIA_LO_A = 5000;
        const double GIA_LO_B = 6500;
        const double GIA_LO_C = 8000;

        public Form1()
        {
            InitializeComponent();
            this.Load += new EventHandler(Form1_Load);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            SetupSeats();

            this.btnSelect.Click += new EventHandler(btnSelect_Click);
            this.btnCancel.Click += new EventHandler(btnCancel_Click);
            this.btnEnd.Click += new EventHandler(btnEnd_Click);
            lblTotal.Text = "0";
        }
        private void SetupSeats()
        {
            foreach (Control control in groupBox1.Controls)
            {
                if (control is Button seat)
                {
                    seat.BackColor = Color.White;
                    seat.Click += new EventHandler(btnSeat_Click);
                }
            }
        }
        private void btnSeat_Click(object sender, EventArgs e)
        {
            Button clickedSeat = sender as Button;
            if (clickedSeat == null) return;
            if (clickedSeat.BackColor == Color.White)
            {
                clickedSeat.BackColor = Color.Blue;
            }
            else if (clickedSeat.BackColor == Color.Blue)
            {
                clickedSeat.BackColor = Color.White;
            }
            else if (clickedSeat.BackColor == Color.Yellow)
            {
                MessageBox.Show("Vị trí này đã được bán vé!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            double tongTien = 0;
            foreach (Control control in groupBox1.Controls)
            {
                if (control is Button seat)
                {
                    if (seat.BackColor == Color.Blue)
                    {
                        seat.BackColor = Color.Yellow;
                        tongTien += GetPrice(seat);
                    }
                }
            }
            double tienHienTai = 0;
            double.TryParse(lblTotal.Text, out tienHienTai);

            lblTotal.Text = (tienHienTai + tongTien).ToString();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            foreach (Control control in groupBox1.Controls)
            {
                if (control is Button seat)
                {
                    if (seat.BackColor == Color.Blue)
                    {
                        seat.BackColor = Color.White;
                    }
                }
            }
            lblTotal.Text = "0";
        }
        private void btnEnd_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private double GetPrice(Button seat)
        {
            int seatNumber = int.Parse(seat.Text);

            if (seatNumber >= 1 && seatNumber <= 5)
            {
                return GIA_LO_A;
            }
            else if (seatNumber >= 6 && seatNumber <= 10)
            {
                return GIA_LO_B; 
            }
            else 
            {
                return GIA_LO_C;
            }
        }
        private void button11_Click(object sender, EventArgs e)
        {
        }
    }
}