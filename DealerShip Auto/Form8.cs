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
    public partial class AudiA7 : Form
    {
        public AudiA7()
        {
            InitializeComponent();
            button2.BringToFront();
            pictureBox1.SendToBack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AudiList pag = new AudiList();
            this.Hide();
            pag.Show();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numsOnly = e.KeyChar;
            if (!char.IsDigit(numsOnly) && numsOnly != 8)
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBoxA7.Text;
            switch (text)
            {
                case "1":
                    {
                        CarA7 pag = new CarA7();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "2":
                    {
                        PretA7 pag = new PretA7();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "3":
                    {
                        TestA7 pag = new TestA7();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "4":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabel de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "5":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "6":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "7":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "8":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "9":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "0":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos", "Atențiune", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case null: break;
            }
        }
    }
}
