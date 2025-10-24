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
    public partial class BMWList : Form
    {
        public BMWList()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lista lista = new Lista();
            this.Hide();
            lista.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BMWM4 pag = new BMWM4();
            this.Hide();
            pag.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            M5 pag = new M5();
            this.Hide();
            pag.Show();
        }
    }
}
