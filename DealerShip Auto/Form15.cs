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
    public partial class PretM4 : Form
    {
        public static PretM4 instance;
        public Label labelM4ChangeText;
        public PretM4()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
            instance = this;
            labelM4ChangeText = label2;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BMWM4 pag = new BMWM4();
            this.Hide();
            pag.Show();
        }
    }
}
