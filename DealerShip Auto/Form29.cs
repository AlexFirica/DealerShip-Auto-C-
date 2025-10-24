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
    public partial class PretC63S : Form
    {
        public static PretC63S instance;
        public Label labelC63SChangeText;
        public PretC63S()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
            instance = this;
            labelC63SChangeText = labelC63S;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            C63S pag = new C63S();
            this.Hide();
            pag.Show();
        }
    }
}
