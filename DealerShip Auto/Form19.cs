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
    public partial class CarCL63S : Form
    {
        public CarCL63S()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CL63S pag=new CL63S();
            this.Hide();
            pag.Show();
        }
    }
}
