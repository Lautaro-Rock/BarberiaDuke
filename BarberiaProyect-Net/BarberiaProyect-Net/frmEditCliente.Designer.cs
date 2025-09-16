namespace BarberiaProyect_Net
{
    partial class frmEditCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditCliente));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            NameEditBox = new Label();
            TelefonoEditBox = new Label();
            EditFechaBox = new Label();
            EditNameBox = new TextBox();
            EditCelBox = new TextBox();
            EditTimeBox = new DateTimePicker();
            button1 = new Button();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(224, 51);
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
            label1.Location = new Point(172, 129);
            label1.Name = "label1";
            label1.Size = new Size(158, 23);
            label1.TabIndex = 1;
            label1.Text = "Editar Cliente";
            // 
            // NameEditBox
            // 
            NameEditBox.AutoSize = true;
            NameEditBox.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            NameEditBox.Location = new Point(36, 192);
            NameEditBox.Name = "NameEditBox";
            NameEditBox.Size = new Size(130, 18);
            NameEditBox.TabIndex = 2;
            NameEditBox.Text = "Editar nombre:";
            // 
            // TelefonoEditBox
            // 
            TelefonoEditBox.AutoSize = true;
            TelefonoEditBox.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            TelefonoEditBox.Location = new Point(29, 234);
            TelefonoEditBox.Name = "TelefonoEditBox";
            TelefonoEditBox.Size = new Size(137, 18);
            TelefonoEditBox.TabIndex = 3;
            TelefonoEditBox.Text = "Editar Telefono:";
            // 
            // EditFechaBox
            // 
            EditFechaBox.AutoSize = true;
            EditFechaBox.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            EditFechaBox.Location = new Point(35, 277);
            EditFechaBox.Name = "EditFechaBox";
            EditFechaBox.Size = new Size(131, 18);
            EditFechaBox.TabIndex = 4;
            EditFechaBox.Text = "Editar registro:";
            // 
            // EditNameBox
            // 
            EditNameBox.Location = new Point(172, 192);
            EditNameBox.Name = "EditNameBox";
            EditNameBox.Size = new Size(243, 23);
            EditNameBox.TabIndex = 5;
            // 
            // EditCelBox
            // 
            EditCelBox.Location = new Point(172, 234);
            EditCelBox.Name = "EditCelBox";
            EditCelBox.Size = new Size(243, 23);
            EditCelBox.TabIndex = 6;
            // 
            // EditTimeBox
            // 
            EditTimeBox.CustomFormat = "\"yyyy-MM-dd\"";
            EditTimeBox.Format = DateTimePickerFormat.Custom;
            EditTimeBox.Location = new Point(172, 274);
            EditTimeBox.Name = "EditTimeBox";
            EditTimeBox.Size = new Size(243, 23);
            EditTimeBox.TabIndex = 7;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatAppearance.BorderSize = 3;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(118, 335);
            button1.Name = "button1";
            button1.Size = new Size(268, 30);
            button1.TabIndex = 8;
            button1.Text = "Editar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 9F);
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(135, 15);
            label2.TabIndex = 9;
            label2.Text = "N° de cliente seleccionado:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 9F);
            label3.Location = new Point(147, 10);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 10;
            label3.Text = "label3";
            // 
            // frmEditCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 377);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(EditTimeBox);
            Controls.Add(EditCelBox);
            Controls.Add(EditNameBox);
            Controls.Add(EditFechaBox);
            Controls.Add(TelefonoEditBox);
            Controls.Add(NameEditBox);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmEditCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditCliente";
            Load += frmEditCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label NameEditBox;
        private Label TelefonoEditBox;
        private Label EditFechaBox;
        private TextBox EditNameBox;
        private TextBox EditCelBox;
        private DateTimePicker EditTimeBox;
        private Button button1;
        private Label label2;
        private Label label3;
    }
}