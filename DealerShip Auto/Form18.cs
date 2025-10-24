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
    public partial class CL63S : Form
    {
        public CL63S()
        {
            InitializeComponent();
            button1.BringToFront();
            pictureBox1.SendToBack();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MercedesList pag = new MercedesList();
            this.Hide();
            pag.Show();
        }

        private void textBoxCL63S_KeyPress(object sender, KeyPressEventArgs e)
        {
            char numsOnly = e.KeyChar;
            if (!char.IsDigit(numsOnly) && numsOnly != 8)
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBoxCL63S.Text;
            switch (text)
            {
                case "1":
                    {
                        //AudiR8Specs pag = new AudiR8Specs();
                        this.Hide();
                       // pag.Show();
                        break;
                    }
                case "2":
                    {
                       // AudiR8Pret pag = new AudiR8Pret();
                        this.Hide();
                       // pag.Show();
                        break;
                    }
                case "3":
                    {
                        
                        break;
                    }
                case "4":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos","Atențiune",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                        break;
                    }
                case "5":
                    {
                        MessageBox.Show("Alege una dintre optiuniile din tabelul de mai jos","Atențiune",MessageBoxButtons.OK,MessageBoxIcon.Warning);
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
