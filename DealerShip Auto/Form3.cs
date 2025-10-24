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
    public partial class AudiList : Form
    {
        public AudiList()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lista pag = new Lista();
            this.Hide();
            pag.Show();
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AudiList_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AudiR8 pag = new AudiR8();
            this.Hide();
            pag.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AudiA7 pag = new AudiA7();
            this.Hide();
            pag.Show();
        }
    }
}
