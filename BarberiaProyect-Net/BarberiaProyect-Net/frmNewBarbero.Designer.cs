namespace BarberiaProyect_Net
{
    partial class frmNewBarbero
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewBarbero));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            RegisterNameBox = new TextBox();
            RegisterCorreoBox = new TextBox();
            RegisterPassBox = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Bold);
            label1.Location = new Point(120, 115);
            label1.Name = "label1";
            label1.Size = new Size(272, 23);
            label1.TabIndex = 0;
            label1.Text = "Registrar nuevo barbero";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(231, 39);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(40, 195);
            label2.Name = "label2";
            label2.Size = new Size(165, 18);
            label2.TabIndex = 2;
            label2.Text = "Ingrese el nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(52, 235);
            label3.Name = "label3";
            label3.Size = new Size(159, 18);
            label3.TabIndex = 3;
            label3.Text = "Ingrese el correo: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(14, 281);
            label4.Name = "label4";
            label4.Size = new Size(193, 18);
            label4.TabIndex = 4;
            label4.Text = "Ingrese la contraseña:";
            // 
            // RegisterNameBox
            // 
            RegisterNameBox.Location = new Point(211, 195);
            RegisterNameBox.Name = "RegisterNameBox";
            RegisterNameBox.Size = new Size(236, 23);
            RegisterNameBox.TabIndex = 5;
            // 
            // RegisterCorreoBox
            // 
            RegisterCorreoBox.Location = new Point(211, 235);
            RegisterCorreoBox.Name = "RegisterCorreoBox";
            RegisterCorreoBox.Size = new Size(236, 23);
            RegisterCorreoBox.TabIndex = 6;
            // 
            // RegisterPassBox
            // 
            RegisterPassBox.Location = new Point(211, 276);
            RegisterPassBox.Name = "RegisterPassBox";
            RegisterPassBox.Size = new Size(236, 23);
            RegisterPassBox.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(136, 343);
            button1.Name = "button1";
            button1.Size = new Size(234, 29);
            button1.TabIndex = 8;
            button1.Text = "Registrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // frmNewBarbero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 383);
            Controls.Add(button1);
            Controls.Add(RegisterPassBox);
            Controls.Add(RegisterCorreoBox);
            Controls.Add(RegisterNameBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Name = "frmNewBarbero";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNewBarbero";
            Load += frmNewBarbero_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox RegisterNameBox;
        private TextBox RegisterCorreoBox;
        private TextBox RegisterPassBox;
        private Button button1;
    }
}