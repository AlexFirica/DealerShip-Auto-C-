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
    public partial class CarC63S : Form
    {
        public CarC63S()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            C63S pag = new C63S();
            this.Hide();
            pag.Show();
        }
    }
}
