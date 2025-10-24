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
    public partial class BMWM4 : Form
    {
        public BMWM4()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BMWList pag = new BMWList();
            this.Hide();
            pag.Show();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numsOnly = e.KeyChar;
            if (!char.IsDigit(numsOnly) && numsOnly != 8)
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBoxM4.Text;
            switch (text)
            {
                case "1":
                    {
                        CarM4 pag = new CarM4();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "2":
                    {
                        PretM4 pag = new PretM4();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "3":
                    {
                        TestM4 pag = new TestM4();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "4":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                        break;
                    }
                case "5":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos","Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "6":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "7":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "8":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "9":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "0":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case null: break;
            }
        }
    }
}
