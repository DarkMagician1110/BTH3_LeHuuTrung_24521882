using System;
using System.Windows.Forms;

namespace Bai01
{
    public partial class ChildForm : Form
    {
        Form1 formCha;

        public ChildForm(Form1 cha)
        {
            InitializeComponent();
            formCha = cha;

            formCha.GhiSuKienCon("Constructor ChildForm()");

            // Gắn sự kiện vòng đời
            this.Load += ChildForm_Load;
            this.Shown += ChildForm_Shown;
            this.Activated += ChildForm_Activated;
            this.Deactivate += ChildForm_Deactivate;
            this.FormClosing += ChildForm_FormClosing;
            this.FormClosed += ChildForm_FormClosed;
        }

        private void ChildForm_Load(object sender, EventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_Load");
        }

        private void ChildForm_Shown(object sender, EventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_Shown");
        }

        private void ChildForm_Activated(object sender, EventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_Activated");
        }

        private void ChildForm_Deactivate(object sender, EventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_Deactivate");
        }

        private void ChildForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_FormClosing");
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            formCha.GhiSuKienCon("ChildForm_FormClosed");
        }
    }
}
