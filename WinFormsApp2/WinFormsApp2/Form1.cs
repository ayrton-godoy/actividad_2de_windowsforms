using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int total = 0;

            if (chkNotebook.Checked) total += 250000;
            if (chkAuriculares.Checked) total += 20000;
            if (chkMouse.Checked) total += 10000;
            if (chkTeclado.Checked) total += 15000;
            if (chkMonitor.Checked) total += 80000;

            lblTotal.Text = "TOTAL: $" + total.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}


