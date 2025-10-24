using Microsoft.VisualBasic;

namespace DealerShip_Auto
{
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var select = MessageBox.Show("Vrei sa iesi?", "Atentiune", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (select == DialogResult.Yes)
                Application.Exit();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            MessageBox.Show("User: user\nParola: parola", "Hint", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxUser.Text == "user" && textBoxParola.Text == "parola")//parola
            {
                Lista pag = new Lista();
                this.Hide();
                pag.Show();
            }
            else MessageBox.Show("Ai gresit user sau parola", "Atentiune", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
}
