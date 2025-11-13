using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai02
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            Random rd = new Random();
            int x = rd.Next(0, this.Width - lblContent.Width);
            int y = rd.Next(0, this.Height - lblContent.Height);
            lblContent.Location = new Point(x, y);
            int m = rd.Next(0, 256);
            int n = rd.Next(0, 256);
            int h = rd.Next(0, 256);
            lblContent.ForeColor = Color.FromArgb(m, n, h);
        }
    }
}
