using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DealerShip_Auto
{
    public partial class PretCLE : Form
    {
        public static PretCLE instance;
        public Label labelCLEChangeText;
        public PretCLE()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
            instance = this;
            labelCLEChangeText = labelCLE;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CLE pag = new CLE();
            this.Hide();
            pag.Show();
        }
    }
}
