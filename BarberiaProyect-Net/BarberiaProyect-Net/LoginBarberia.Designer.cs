namespace BarberiaProyect_Net
{
    partial class LoginBarberia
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
            pictureBox1 = new PictureBox();
            label1 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            textPass = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.DukeImgNew;
            pictureBox1.Location = new Point(94, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(394, 224);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(218, 257);
            label1.Name = "label1";
            label1.Size = new Size(153, 18);
            label1.TabIndex = 1;
            label1.Text = "Ingrese su email";
            // 
            // txtEmail
            // 
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Location = new Point(94, 278);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(394, 23);
            txtEmail.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 12F, FontStyle.Bold);
            label2.Location = new Point(187, 328);
            label2.Name = "label2";
            label2.Size = new Size(206, 18);
            label2.TabIndex = 3;
            label2.Text = "Ingrese su contraseña";
            // 
            // textPass
            // 
            textPass.BorderStyle = BorderStyle.FixedSingle;
            textPass.Location = new Point(94, 349);
            textPass.Name = "textPass";
            textPass.PasswordChar = '*';
            textPass.Size = new Size(394, 23);
            textPass.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(196, 406);
            button1.Name = "button1";
            button1.Size = new Size(194, 32);
            button1.TabIndex = 5;
            button1.Text = "Iniciar Sesion";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // LoginBarberia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(585, 450);
            Controls.Add(button1);
            Controls.Add(textPass);
            Controls.Add(label2);
            Controls.Add(txtEmail);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "LoginBarberia";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LoginBarberia";
            Load += LoginBarberia_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private TextBox textPass;
        private Button button1;
    }
}