using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DealerShip_Auto
{
    public partial class AudiR8 : Form
    {
        public AudiR8()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AudiList pag = new AudiList();
            this.Hide();
            pag.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            //in textbox se pot introduce doar numere
            char numsOnly = e.KeyChar;
            if (!char.IsDigit(numsOnly) && numsOnly != 8)
                e.Handled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string text = textBoxAudiR8.Text;
            switch (text)
            {
                case "1":
                    {
                        CarR8 pag = new CarR8();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "2":
                    {
                        PretR8 pag = new PretR8();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "3":
                    {
                        TestR8 pag = new TestR8();
                        this.Hide();
                        pag.Show();
                        break;
                    }
                case "4":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel","Atentiune!" ,MessageBoxButtons.OK,MessageBoxIcon.Warning);
                        break;
                    }
                case "5":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel", "Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "6":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel","Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "7":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel", "Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "8":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel", "Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "9":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel", "Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case "0":
                    {
                        MessageBox.Show("Alege una dintre optiunile din tabel", "Atentiune!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                    }
                case null: break;
            }
        }
    }
}
