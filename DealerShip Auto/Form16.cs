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
    public partial class TestM4 : Form
    {
        int ct = 0, sem = 0;
        public static TestM4 instance;
        public TestM4()
        {
            InitializeComponent();
            instance = this;
            button2.Visible = false; // renunta
            button3.Visible = false; //verifica
            button4.Visible = false; //dute la premiu
            button5.Visible = false; //incearca din nou
            labelVer.Visible = false;
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            panel5.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)//renunta
        {
            BMWM4 pag = new BMWM4();
            this.Hide();
            pag.Show();
        }

        private void button1_Click(object sender, EventArgs e)//incepe
        {
            button3.Visible = true;//verifica
            button1.Visible = false; //incepe
            button2.Visible = true; //renunta
            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            panel5.Visible = true;

        }

        private void button5_Click(object sender, EventArgs e)//incearca din nou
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
            label3.Text = "";
            label8.Text = "";
            label4.Text = "";
            label10.Text = "";
            label6.Text = "";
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

        private void button3_Click(object sender, EventArgs e)//verifica
        {
            if (checkBox1.Checked == false && checkBox2.Checked == false && checkBox3.Checked == true)
            {
                sem = 1;
                label3.Text = "O";
                label3.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label3.Text = "X";
                label3.ForeColor = Color.Red;
            }
            //intrebarea 2
            if (checkBox14.Checked == false && checkBox15.Checked == true && checkBox13.Checked == false)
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
            //intrebarea 3
            if (checkBox4.Checked == false && checkBox5.Checked == false && checkBox6.Checked == true)
            {
                sem = 1;
                label4.Text = "O";
                label4.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label4.Text = "X";
                label4.ForeColor = Color.Red;
            }
            //intrebarea 4
            if (checkBox11.Checked == true && checkBox10.Checked == false && checkBox12.Checked == false)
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
            //intrebarea 5
            if (checkBox9.Checked == true && checkBox8.Checked == false && checkBox7.Checked == false)
            {
                sem = 1;
                label6.Text = "O";
                label6.ForeColor = Color.Green;
                ct++;
            }
            else
            {
                label6.Text = "X";
                label6.ForeColor = Color.Red;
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

        private void button4_Click(object sender, EventArgs e)
        {
            PretM4 pag = new PretM4();
            this.Hide();
            pag.Show();
            if (ct == 1)//pret initial - 10%
                PretM4.instance.labelM4ChangeText.Text = "58.675$";
            if (ct == 2)//pret initial - 20%
                PretM4.instance.labelM4ChangeText.Text = "52.156$";
            if (ct == 3)//pret initial - 30%
                PretM4.instance.labelM4ChangeText.Text = "35.636$";
            if (ct == 4)//pret initial - 40%
                PretM4.instance.labelM4ChangeText.Text = "39.117$";
            if (ct == 5)//pret initial - 50%
                PretM4.instance.labelM4ChangeText.Text = "32.597$";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}


