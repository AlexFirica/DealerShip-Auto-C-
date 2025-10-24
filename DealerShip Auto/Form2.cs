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
    public partial class Lista : Form
    {
        public Lista()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MainPage pag = new MainPage();
            this.Hide();
            pag.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AudiList pag = new AudiList();
            this.Hide();
            pag.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BMWList pag = new BMWList();
            this.Hide();
            pag.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            BenzList pag = new BenzList();
            this.Hide();
            pag.Show();
        }
    }
}
