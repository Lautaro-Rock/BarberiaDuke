namespace BarberiaProyect_Net
{
    partial class frmNewCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewCliente));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            NombreClienteBox = new TextBox();
            TelefonoClienteBox = new TextBox();
            button1 = new Button();
            DateBox = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(228, 29);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(65, 88);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(120, 132);
            label1.Name = "label1";
            label1.Size = new Size(263, 23);
            label1.TabIndex = 1;
            label1.Text = "Registrar nuevo cliente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(29, 203);
            label2.Name = "label2";
            label2.Size = new Size(166, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre del cliente:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 245);
            label3.Name = "label3";
            label3.Size = new Size(171, 18);
            label3.TabIndex = 3;
            label3.Text = "Telefono del cliente:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(39, 286);
            label4.Name = "label4";
            label4.Size = new Size(156, 18);
            label4.TabIndex = 4;
            label4.Text = "Fecha de registro:";
            label4.Click += label4_Click;
            // 
            // NombreClienteBox
            // 
            NombreClienteBox.Location = new Point(201, 201);
            NombreClienteBox.Name = "NombreClienteBox";
            NombreClienteBox.Size = new Size(228, 23);
            NombreClienteBox.TabIndex = 5;
            // 
            // TelefonoClienteBox
            // 
            TelefonoClienteBox.Location = new Point(201, 243);
            TelefonoClienteBox.Name = "TelefonoClienteBox";
            TelefonoClienteBox.Size = new Size(228, 23);
            TelefonoClienteBox.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(120, 345);
            button1.Name = "button1";
            button1.Size = new Size(271, 31);
            button1.TabIndex = 8;
            button1.Text = "Registrar cliente";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // DateBox
            // 
            DateBox.CustomFormat = "\"yyyy-MM-dd\"";
            DateBox.Format = DateTimePickerFormat.Custom;
            DateBox.Location = new Point(201, 284);
            DateBox.Name = "DateBox";
            DateBox.Size = new Size(228, 23);
            DateBox.TabIndex = 9;
            // 
            // frmNewCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 388);
            Controls.Add(DateBox);
            Controls.Add(button1);
            Controls.Add(TelefonoClienteBox);
            Controls.Add(NombreClienteBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmNewCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNewCliente";
            Load += frmNewCliente_Load;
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
        private TextBox NombreClienteBox;
        private TextBox TelefonoClienteBox;
        private Button button1;
        private DateTimePicker DateBox;
    }
}