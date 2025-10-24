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
    public partial class PretM5 : Form
    {
        public static PretM5 instance;
        public Label labelM5ChangeText;
        public PretM5()
        {
            InitializeComponent();
            instance = this;
            labelM5ChangeText = labelM5;
            button1.BringToFront();
            pictureBox1.SendToBack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            M5 pag = new M5();
            this.Hide();
            pag.Show();
        }
    }
}
