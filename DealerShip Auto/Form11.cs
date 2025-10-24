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
    public partial class TestA7 : Form
    {
        int ct = 0, sem = 0;
        public static TestA7 instance; 
        public TestA7()
        {
            InitializeComponent();
            button1.Visible = true; //incepe
            button2.Visible = false;
            button3.Visible = false;//verifica
            button4.Visible = false; //dute la premiu
            button5.Visible = false; //incearca din nou
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            panel5.Visible = false;
            labelVer.Visible = false;
            instance = this;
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

        private void button2_Click(object sender, EventArgs e)//renunta
        {
            AudiA7 pag = new AudiA7();
            this.Hide();
            pag.Show();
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

        private void button4_Click(object sender, EventArgs e)//dute la premiu
        {
            PretA7 pag = new PretA7();
            this.Hide();
            pag.Show();
            
            if (ct == 1)//pret initial - 10%
                PretA7.instance.labelA7ChangeText.Text = "35099$";
            if (ct == 2)//pret initial - 20%
                PretA7.instance.labelA7ChangeText.Text = "31199$";
            if (ct == 3)//pret initial - 30%
                PretA7.instance.labelA7ChangeText.Text = "27299$";
            if (ct == 4)//pret initial - 40%
                PretA7.instance.labelA7ChangeText.Text = "23399$";
            if (ct == 5)//pret initial - 50%
                PretA7.instance.labelA7ChangeText.Text = "19499$";
        }

        private void button3_Click(object sender, EventArgs e)//verifica
        {
            if (checkBox1.Checked == true && checkBox2.Checked == false && checkBox3.Checked == false)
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
            if (checkBox10.Checked == false && checkBox11.Checked ==true && checkBox12.Checked == false)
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
       
    }
}
