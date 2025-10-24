using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DealerShip_Auto
{
    public partial class PretA7 : Form
    {
        public static PretA7 instance;
        public Label labelA7ChangeText;
        public PretA7()
        {
            InitializeComponent();
            button1.BringToFront();
            instance = this;
            labelA7ChangeText = labelA7;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AudiA7 pag = new AudiA7();
            this.Hide();
            pag.Show();
        }
    }
}
