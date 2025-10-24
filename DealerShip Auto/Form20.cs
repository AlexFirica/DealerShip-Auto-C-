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
    public partial class PretCL63S : Form
    {
        public static PretCL63S instance;
        public static Label labelCL63SChangeText;
        public PretCL63S()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
            instance = this;
            labelCL63SChangeText = label2;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CL63S pag = new CL63S();
            this.Hide();
            pag.Show();
        }
    }
}
