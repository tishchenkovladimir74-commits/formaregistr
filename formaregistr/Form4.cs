using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace formaregistr
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            ShowFormInPanel(new Form1());
            this.MaximizeBox= false;




        }
        public void ShowFormInPanel(Form form)
        {
            panel1.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel1.Dock = DockStyle.Fill;
            panel1.Controls.Add(form);
            form.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
