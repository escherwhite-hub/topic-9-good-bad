using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace topic__9_good_bad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void btnGood_Click(object sender, EventArgs e)
        {
            imgBad.Visible = false;
            imgGood.Visible = true;
        }

        private void btnBad_Click(object sender, EventArgs e)
        {
            imgGood.Visible = false;
            imgBad.Visible = true;

        }
    } 
}
