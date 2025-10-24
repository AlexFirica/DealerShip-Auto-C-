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
    
    
    public partial class TestR8 : Form
    {
        int ct = 0, sem = 0;
        public static TestR8 instance; //pentru a modifica label-ul din form 6
        public TestR8()
        {
            InitializeComponent();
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
            instance = this;

        }

        private void button1_Click(object sender, EventArgs e)//button incepe testul
        {
            button1.Visible = false; //incepe
            button2.Visible = true; //renunta
            button3.Visible = true;//verifica
            panel1.Visible = true;
            panel2.Visible = true;
            panel3.Visible = true;
            panel4.Visible = true;
            panel5.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)//button renunta
        {
            AudiR8 pag = new AudiR8();
            this.Hide();
            pag.Show();
        }

        private void button4_Click(object sender, EventArgs e) //button premiul -> deschide pag pret si modifica pret
        {
            PretR8 pag = new PretR8();
            this.Hide();
            pag.Show();
           
            if (ct == 1)//pret initial - 10%
                PretR8.instance.labelR8ChangeText.Text = "110.699$";
            if (ct == 2)//pret initial - 20%
                PretR8.instance.labelR8ChangeText.Text = "98.399$";
            if (ct == 3)//pret initial - 30%
                PretR8.instance.labelR8ChangeText.Text = "86.099$";
            if (ct == 4)//pret initial - 40%
                PretR8.instance.labelR8ChangeText.Text = "73.799$";
            if (ct == 5)//pret initial - 50%
                PretR8.instance.labelR8ChangeText.Text = "61.699$";
        }

        private void button3_Click(object sender, EventArgs e) //button verifica
        {
            
            //intrebarea 1
            if (checkBox1.Checked == false && checkBox2.Checked == false && checkBox3.Checked == true)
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
             if(checkBox4.Checked==false && checkBox5.Checked==true && checkBox6.Checked==false)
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
             if(checkBox7.Checked==false && checkBox8.Checked==false && checkBox9.Checked==true)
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
            if(checkBox15.Checked==true&& checkBox13.Checked==false&&checkBox14.Checked==false)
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
    }
}
