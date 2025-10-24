namespace DealerShip_Auto
{
    partial class MainPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainPage));
            Exit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label8 = new Label();
            textBoxUser = new TextBox();
            textBoxParola = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // Exit
            // 
            Exit.BackColor = Color.White;
            Exit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exit.Location = new Point(12, 693);
            Exit.Name = "Exit";
            Exit.Size = new Size(180, 50);
            Exit.TabIndex = 0;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = false;
            Exit.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 6);
            label1.Name = "label1";
            label1.Size = new Size(105, 38);
            label1.TabIndex = 1;
            label1.Text = "Nume:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 44);
            label2.Name = "label2";
            label2.Size = new Size(233, 31);
            label2.TabIndex = 2;
            label2.Text = "Firică Ion Alexandru";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label3.Location = new Point(413, 9);
            label3.Name = "label3";
            label3.Size = new Size(267, 38);
            label3.TabIndex = 3;
            label3.Text = "Atestat Profesional";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 75);
            label4.Name = "label4";
            label4.Size = new Size(304, 38);
            label4.TabIndex = 4;
            label4.Text = "Profesor coordonator:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(12, 113);
            label5.Name = "label5";
            label5.Size = new Size(348, 31);
            label5.TabIndex = 5;
            label5.Text = "Prof. Voicea Loredana-Mihaela";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label8.Location = new Point(12, 177);
            label8.Name = "label8";
            label8.Size = new Size(75, 31);
            label8.TabIndex = 8;
            label8.Text = "Login";
            // 
            // textBoxUser
            // 
            textBoxUser.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxUser.Location = new Point(12, 211);
            textBoxUser.Name = "textBoxUser";
            textBoxUser.PlaceholderText = "User";
            textBoxUser.Size = new Size(180, 34);
            textBoxUser.TabIndex = 9;
            // 
            // textBoxParola
            // 
            textBoxParola.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxParola.Location = new Point(12, 251);
            textBoxParola.Name = "textBoxParola";
            textBoxParola.PasswordChar = '*';
            textBoxParola.PlaceholderText = "Parola";
            textBoxParola.Size = new Size(180, 34);
            textBoxParola.TabIndex = 10;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 291);
            button1.Name = "button1";
            button1.Size = new Size(87, 35);
            button1.TabIndex = 11;
            button1.Text = "Hint";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(105, 291);
            button2.Name = "button2";
            button2.Size = new Size(87, 35);
            button2.TabIndex = 12;
            button2.Text = "Submit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1049, 755);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxParola);
            Controls.Add(textBoxUser);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Exit);
            DoubleBuffered = true;
            Name = "MainPage";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Firicels Dealership";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Exit;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label8;
        private TextBox textBoxUser;
        private TextBox textBoxParola;
        private Button button1;
        private Button button2;
    }
}
