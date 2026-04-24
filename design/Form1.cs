using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace design
{
    public partial class Form1 : Form
    {
       
        PrivateFontCollection pfc = new PrivateFontCollection();
        
        public Form1()
        {
            InitializeComponent();
            LoadCustomFonts();
        }

        private void LoadCustomFonts()
        {
            // Path to the font file in your application folder
            string fontPath = Path.Combine(Application.StartupPath, "Resources", "Genshin Impact DRIP FONT.ttf");

            // Add the font to the collection
            pfc.AddFontFile(fontPath);

            // Apply it to your controls (Label, TextBox, etc.)
            // Use the name exactly as it appears in the font file, not the filename
            Lbl_Logo.Font = new Font(pfc.Families[0], 36, FontStyle.Regular);
            label1.Font = new Font(pfc.Families[0], 32, FontStyle.Regular);
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCustomFonts();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ControlBox3_Click(object sender, EventArgs e)
        {

        }

        private void Lbl_Logo_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            // Initialize the loading form
            Form2 loadingScreen = new Form2();
            loadingScreen.Show();

            // Hide the login form
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
