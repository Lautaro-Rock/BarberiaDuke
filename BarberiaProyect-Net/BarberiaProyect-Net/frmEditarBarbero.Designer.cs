namespace BarberiaProyect_Net
{
    partial class frmEditarBarbero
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarBarbero));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            EditBarberoName = new TextBox();
            EditBarberoCorreo = new TextBox();
            EditBarberoPass = new TextBox();
            label6 = new Label();
            idBarbero = new Label();
            StateBox = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(195, 40);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Bold);
            label1.Location = new Point(144, 121);
            label1.Name = "label1";
            label1.Size = new Size(164, 23);
            label1.TabIndex = 1;
            label1.Text = "Editar barbero";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(45, 177);
            label2.Name = "label2";
            label2.Size = new Size(130, 18);
            label2.TabIndex = 2;
            label2.Text = "Editar nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(56, 216);
            label3.Name = "label3";
            label3.Size = new Size(119, 18);
            label3.TabIndex = 3;
            label3.Text = "Editar correo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(17, 258);
            label4.Name = "label4";
            label4.Size = new Size(158, 18);
            label4.TabIndex = 4;
            label4.Text = "Editar contraseña:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label5.Location = new Point(11, 294);
            label5.Name = "label5";
            label5.Size = new Size(167, 18);
            label5.TabIndex = 5;
            label5.Text = "Seleccionar estado:";
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(118, 351);
            button1.Name = "button1";
            button1.Size = new Size(224, 27);
            button1.TabIndex = 6;
            button1.Text = "Editar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // EditBarberoName
            // 
            EditBarberoName.Location = new Point(182, 175);
            EditBarberoName.Name = "EditBarberoName";
            EditBarberoName.Size = new Size(231, 23);
            EditBarberoName.TabIndex = 7;
            // 
            // EditBarberoCorreo
            // 
            EditBarberoCorreo.Location = new Point(182, 214);
            EditBarberoCorreo.Name = "EditBarberoCorreo";
            EditBarberoCorreo.Size = new Size(231, 23);
            EditBarberoCorreo.TabIndex = 8;
            // 
            // EditBarberoPass
            // 
            EditBarberoPass.Location = new Point(182, 253);
            EditBarberoPass.Name = "EditBarberoPass";
            EditBarberoPass.Size = new Size(231, 23);
            EditBarberoPass.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(12, 9);
            label6.Name = "label6";
            label6.Size = new Size(136, 15);
            label6.TabIndex = 11;
            label6.Text = "Id de barbero seleccionado:";
            // 
            // idBarbero
            // 
            idBarbero.AutoSize = true;
            idBarbero.Font = new Font("Times New Roman", 9F);
            idBarbero.Location = new Point(151, 10);
            idBarbero.Name = "idBarbero";
            idBarbero.Size = new Size(35, 15);
            idBarbero.TabIndex = 12;
            idBarbero.Text = "label7";
            idBarbero.Click += idBarbero_Click;
            // 
            // StateBox
            // 
            StateBox.FormattingEnabled = true;
            StateBox.Location = new Point(182, 292);
            StateBox.Name = "StateBox";
            StateBox.Size = new Size(231, 23);
            StateBox.TabIndex = 13;
            StateBox.SelectedIndexChanged += StateBox_SelectedIndexChanged;
            // 
            // frmEditarBarbero
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(453, 390);
            Controls.Add(StateBox);
            Controls.Add(idBarbero);
            Controls.Add(label6);
            Controls.Add(EditBarberoPass);
            Controls.Add(EditBarberoCorreo);
            Controls.Add(EditBarberoName);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmEditarBarbero";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditarBarbero";
            Load += frmEditarBarbero_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
        private TextBox EditBarberoName;
        private TextBox EditBarberoCorreo;
        private TextBox EditBarberoPass;
        private Label label6;
        private Label idBarbero;
        private ComboBox StateBox;
    }
}