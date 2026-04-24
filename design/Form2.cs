using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace design
{
    public partial class Form2 : Form
    {
       
        List<Guna.UI2.WinForms.Guna2Panel> allPanels; 
        List<Guna.UI2.WinForms.Guna2Panel> availablePanels; 
        Guna.UI2.WinForms.Guna2Panel currentPanel = null;
        Random rng = new Random();
        int progressValue = 0;
        public Form2()
        {
            InitializeComponent();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
           
        allPanels = new List<Guna.UI2.WinForms.Guna2Panel> {
        guna2Panel1, guna2Panel2, guna2Panel3, guna2Panel4,
        guna2Panel5, guna2Panel6, guna2Panel7, guna2Panel8, guna2Panel9, guna2Panel10
        };

            availablePanels = new List<Guna.UI2.WinForms.Guna2Panel>(allPanels);

            foreach (var p in allPanels) p.Visible = false;

            timer1.Start();
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {
                    }

        private void guna2CirclePictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox3_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox6_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void guna2CirclePictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CirclePictureBox5_Click_1(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
            progressValue += 1;
            guna2ProgressBar1.Value = progressValue;

            if (progressValue < 40) timer1.Interval = 180;
            else if (progressValue < 80) timer1.Interval = 70;
            else timer1.Interval = 30;

            if (progressValue % 3 == 0)
            {

                if (currentPanel != null) currentPanel.Visible = false;

                if (availablePanels.Count == 0)
                {
                    availablePanels = new List<Guna.UI2.WinForms.Guna2Panel>(allPanels);
                }

                int index = rng.Next(availablePanels.Count);
                currentPanel = availablePanels[index];
                

                currentPanel.Visible = true;
                guna2Transition1.ShowSync(availablePanels[index]);

                availablePanels.RemoveAt(index);
            }

            if (progressValue >= 100)
            {
                timer1.Stop();
                if (currentPanel != null) currentPanel.Visible = false;
                dashboard1 main = new dashboard1();
                main.Show();
                this.Close();
            }
        }

        private void guna2ProgressBar1_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
