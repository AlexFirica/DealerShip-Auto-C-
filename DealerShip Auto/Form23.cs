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
    public partial class CarM5 : Form
    {
        public CarM5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            M5 pag = new M5();
            this.Hide();
            pag.Show();
        }
    }
}
