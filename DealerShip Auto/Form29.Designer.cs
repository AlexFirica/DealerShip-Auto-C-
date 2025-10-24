namespace DealerShip_Auto
{
    partial class PretC63S
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PretC63S));
            button1 = new Button();
            label1 = new Label();
            labelC63S = new Label();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 693);
            button1.Name = "button1";
            button1.Size = new Size(180, 50);
            button1.TabIndex = 0;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(438, 105);
            label1.Name = "label1";
            label1.Size = new Size(212, 41);
            label1.TabIndex = 1;
            label1.Text = "Prețul mașinii";
            // 
            // labelC63S
            // 
            labelC63S.AutoSize = true;
            labelC63S.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelC63S.Location = new Point(471, 175);
            labelC63S.Name = "labelC63S";
            labelC63S.Size = new Size(149, 46);
            labelC63S.TabIndex = 2;
            labelC63S.Text = "57.000$";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 401);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1025, 342);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // PretC63S
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonShadow;
            ClientSize = new Size(1049, 755);
            Controls.Add(pictureBox1);
            Controls.Add(labelC63S);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "PretC63S";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Preț Mercedes Benz C63S";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label labelC63S;
        private PictureBox pictureBox1;
    }
}