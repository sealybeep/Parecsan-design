using Guna.UI2.WinForms;
using System.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // This is the most important one!

namespace design
{
    public partial class dashboard1 : Form
    {
        public dashboard1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton2_Click(object sender, EventArgs e)
        {
            // form2 object
            dashboard2 guna2 = new dashboard2();


            // 1 modeless dialog, Show()
            //guna2.Show();

            // 2 modal dialog, ShowDialog()
            guna2.ShowDialog();
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void show_BTN_Click(object sender, EventArgs e)
        {
            guna2ImageRadioButton1.Visible = true;
            hide_BTN.Visible = true;
            show_BTN.Visible = false;
            guna2Panel1.Visible = false;
            guna2Panel1.Width = 246;
            guna2Transition1.ShowSync(guna2Panel1);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void hide_BTN_Click(object sender, EventArgs e)
        {
            guna2ImageRadioButton1.Visible = true;
            guna2Panel1.Visible = false;
            hide_BTN.Visible = false;
            show_BTN.Visible = true;
            guna2Panel1.Width = 43;
            guna2Transition1.ShowSync(guna2Panel1);
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void hide_BTN_Click_1(object sender, EventArgs e)
        {
            guna2ImageRadioButton1.Visible = true;
            guna2Panel1.Visible = false;
            hide_BTN.Visible = false;
            show_BTN.Visible = true;
            guna2Panel1.Width = 43;
            guna2Transition1.ShowSync(guna2Panel1);
        }

        private void guna2Panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientButton2_Click_1(object sender, EventArgs e)
        {
            // form2 object
            dashboard2 guna2 = new dashboard2();


            // 1 modeless dialog, Show()
            //guna2.Show();

            // 2 modal dialog, ShowDialog()
            guna2.ShowDialog();
        }

        private void show_BTN_Click_1(object sender, EventArgs e)
        {
            guna2ImageRadioButton1.Visible = true;
            hide_BTN.Visible = true;
            show_BTN.Visible = false;
            guna2Panel1.Visible = false;
            guna2Panel1.Width = 184;
            guna2Transition1.ShowSync(guna2Panel1);
        }

        private void dashboard1_Load(object sender, EventArgs e)
        {

        }
    }
}


