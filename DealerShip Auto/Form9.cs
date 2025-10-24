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
    public partial class CarA7 : Form
    {
        public CarA7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AudiA7 pag = new AudiA7();
            this.Hide();
            pag.Show();
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
