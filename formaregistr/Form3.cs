using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace formaregistr
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer, true);
            label1.BackColor = Color.Transparent;
            label1.Parent = this;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.Parent = this;
        }



        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.LightBlue,
                Color.DarkBlue,
                90))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ((Form4)this.ParentForm).ShowFormInPanel(new Form1());

        }
    }
}
