using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace DealerShip_Auto
{
    public partial class M5 : Form
    {
        public M5()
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

        private void textBoxM5_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numsOnly = e.KeyChar;
            if (!char.IsDigit(numsOnly) && numsOnly != 8)
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBoxM5.Text;
            switch (text)
            {
                case "1":
                    {
                        CarM5 pag = new CarM5();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "2":
                    {
                        PretM5 pag = new PretM5();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "3":
                    {
                        TestM5 pag = new TestM5();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "4":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "5":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "6":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "7":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "8":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "9":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "0":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos!", "Atențiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case null: break;
            }
        }
    }
}
