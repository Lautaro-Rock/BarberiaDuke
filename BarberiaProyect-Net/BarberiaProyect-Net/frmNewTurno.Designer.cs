namespace BarberiaProyect_Net
{
    partial class frmNewTurno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewTurno));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SelectBarberoBox = new ComboBox();
            SelectServicioBox = new ComboBox();
            SelectClienteBox = new ComboBox();
            SelectFechaTime = new DateTimePicker();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(217, 23);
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
            label1.Location = new Point(174, 106);
            label1.Name = "label1";
            label1.Size = new Size(144, 23);
            label1.TabIndex = 1;
            label1.Text = "Nuevo turno";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(28, 166);
            label2.Name = "label2";
            label2.Size = new Size(180, 18);
            label2.TabIndex = 2;
            label2.Text = "Seleccionar barbero: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(28, 208);
            label3.Name = "label3";
            label3.Size = new Size(173, 18);
            label3.TabIndex = 3;
            label3.Text = "Seleccionar servicio:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(37, 248);
            label4.Name = "label4";
            label4.Size = new Size(164, 18);
            label4.TabIndex = 4;
            label4.Text = "Seleccionar cliente:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label5.Location = new Point(61, 289);
            label5.Name = "label5";
            label5.Size = new Size(140, 18);
            label5.TabIndex = 5;
            label5.Text = "Fecha del turno:";
            // 
            // SelectBarberoBox
            // 
            SelectBarberoBox.FormattingEnabled = true;
            SelectBarberoBox.Location = new Point(209, 165);
            SelectBarberoBox.Name = "SelectBarberoBox";
            SelectBarberoBox.Size = new Size(217, 23);
            SelectBarberoBox.TabIndex = 6;
            SelectBarberoBox.SelectedIndexChanged += SelectBarberoBox_SelectedIndexChanged;
            // 
            // SelectServicioBox
            // 
            SelectServicioBox.FormattingEnabled = true;
            SelectServicioBox.Location = new Point(207, 207);
            SelectServicioBox.Name = "SelectServicioBox";
            SelectServicioBox.Size = new Size(219, 23);
            SelectServicioBox.TabIndex = 7;
            // 
            // SelectClienteBox
            // 
            SelectClienteBox.FormattingEnabled = true;
            SelectClienteBox.Location = new Point(207, 248);
            SelectClienteBox.Name = "SelectClienteBox";
            SelectClienteBox.Size = new Size(219, 23);
            SelectClienteBox.TabIndex = 8;
            // 
            // SelectFechaTime
            // 
            SelectFechaTime.CustomFormat = "\"dd/MM/yyyy HH:mm\"";
            SelectFechaTime.Format = DateTimePickerFormat.Custom;
            SelectFechaTime.Location = new Point(207, 289);
            SelectFechaTime.Name = "SelectFechaTime";
            SelectFechaTime.ShowUpDown = true;
            SelectFechaTime.Size = new Size(219, 23);
            SelectFechaTime.TabIndex = 9;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(118, 358);
            button1.Name = "button1";
            button1.Size = new Size(262, 29);
            button1.TabIndex = 10;
            button1.Text = "Nuevo turno";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // frmNewTurno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 399);
            Controls.Add(button1);
            Controls.Add(SelectFechaTime);
            Controls.Add(SelectClienteBox);
            Controls.Add(SelectServicioBox);
            Controls.Add(SelectBarberoBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmNewTurno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNewTurno";
            Load += frmNewTurno_Load;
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
        private ComboBox SelectBarberoBox;
        private ComboBox SelectServicioBox;
        private ComboBox SelectClienteBox;
        private DateTimePicker SelectFechaTime;
        private Button button1;
    }
}