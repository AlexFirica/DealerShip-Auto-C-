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
    public partial class TestC63S : Form
    {
        int ct = 0, sem = 0;
        public static TestC63S instance;

        public TestC63S()
        {
            InitializeComponent();
            instance = this;
            button1.Visible = true;
            button2.Visible = false;
            button3.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            panel5.Visible = false;
            labelVer.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)//incepe
        {
            button1.Visible = false;
            button2.Visible = true;
            button3.Visible = true;
            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            panel5.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)//renunta
        {
            C63S pag = new C63S();
            this.Hide();
            pag.Show();
        }

        private void button3_Click(object sender, EventArgs e)//verifica
        {
            if (checkBox1.Checked == false && checkBox2.Checked == true && checkBox3.Checked == false)
            {
                sem = 1;
                label7.Text = "O";
                label7.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label7.Text = "X";
                label7.ForeColor = Color.Red;
            }
            //intrebarea 2
            if (checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == true)
            {
                sem = 1;
                label8.Text = "O";
                label8.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label8.Text = "X";
                label8.ForeColor = Color.Red;
            }
            //intrebarea 3
            if (checkBox7.Checked == true && checkBox8.Checked == false && checkBox9.Checked == false)
            {
                sem = 1;
                label9.Text = "O";
                label9.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label9.Text = "X";
                label9.ForeColor = Color.Red;
            }
            //intrebarea 4
            if (checkBox10.Checked == true && checkBox11.Checked == false && checkBox12.Checked == false)
            {
                sem = 1;
                label10.Text = "O";
                label10.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label10.Text = "X";
                label10.ForeColor = Color.Red;
            }
            //intrebarea 5
            if (checkBox15.Checked == true && checkBox13.Checked == false && checkBox14.Checked == false)
            {
                sem = 1;
                label11.Text = "O";
                label11.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label11.Text = "X";
                label11.ForeColor = Color.Red;
            }

            //buton verifica solutia
            if (sem == 0)
            {
                button5.Visible = true;
                button3.Visible = false;
                labelVer.Text = "Ai raspuns corect la " + ct.ToString() + " întrebări!";
                labelVer.Visible = true;
            }
            else if (sem == 1)
            {
                button3.Visible = false;
                button4.Visible = true;
                button5.Visible = true;
                labelVer.Text = "Ai raspuns corect la " + ct.ToString() + " întrebări!";
                labelVer.Visible = true;
            }
            if (ct == 1)
            {
                button3.Visible = false;
                button4.Visible = true;
                button5.Visible = true;
                labelVer.Text = "Ai raspuns corect la " + ct.ToString() + " întrebare!";
                labelVer.Visible = true;
            }
        }

        private void button4_Click(object sender, EventArgs e)//dute
        {
            PretC63S pag = new PretC63S();
            this.Hide();
            pag.Show();
            if (ct == 1)//pret initial - 10%
                PretC63S.instance.labelC63SChangeText.Text = "51.300$";
            if (ct == 2)//pret initial - 20%
                PretC63S.instance.labelC63SChangeText.Text = "45.600$";
            if (ct == 3)//pret initial - 30%
                PretC63S.instance.labelC63SChangeText.Text = "39.900$";
            if (ct == 4)//pret initial - 40%
                PretC63S.instance.labelC63SChangeText.Text = "34.200$";
            if (ct == 5)//pret initial - 50%
                PretC63S.instance.labelC63SChangeText.Text = "28.500$";
        }

        private void button5_Click(object sender, EventArgs e)//incearca
        {
            button1.Visible = false; //incepe
            button2.Visible = true; //renunta
            button3.Visible = true;//verifica
            button5.Visible = false;
            button4.Visible = false;

            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            panel5.Visible = true;
            labelVer.Text = "";
            label7.Text = "";
            label8.Text = "";
            label9.Text = "";
            label10.Text = "";
            label11.Text = "";
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
            checkBox8.Checked = false;
            checkBox9.Checked = false;
            checkBox10.Checked = false;
            checkBox11.Checked = false;
            checkBox12.Checked = false;
            checkBox13.Checked = false;
            checkBox14.Checked = false;
            checkBox15.Checked = false;
            ct = 0;
            sem = 0;
        }
    }
}
