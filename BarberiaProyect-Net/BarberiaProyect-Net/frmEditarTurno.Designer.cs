namespace BarberiaProyect_Net
{
    partial class frmEditarTurno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarTurno));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            EditBarbero = new ComboBox();
            EditTipoCorte = new ComboBox();
            editCliente = new ComboBox();
            dateTimeFecha = new DateTimePicker();
            button1 = new Button();
            label2 = new Label();
            idElegido = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(234, 25);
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
            label1.Location = new Point(195, 109);
            label1.Name = "label1";
            label1.Size = new Size(140, 23);
            label1.TabIndex = 1;
            label1.Text = "Editar turno";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(33, 170);
            label3.Name = "label3";
            label3.Size = new Size(175, 18);
            label3.TabIndex = 3;
            label3.Text = "Seleccionar barbero:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(19, 211);
            label4.Name = "label4";
            label4.Size = new Size(189, 18);
            label4.TabIndex = 4;
            label4.Text = "Seleccionar tipo corte:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label5.Location = new Point(43, 253);
            label5.Name = "label5";
            label5.Size = new Size(164, 18);
            label5.TabIndex = 5;
            label5.Text = "Seleccionar cliente:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label6.Location = new Point(52, 294);
            label6.Name = "label6";
            label6.Size = new Size(155, 18);
            label6.TabIndex = 6;
            label6.Text = "Seleccionar fecha:";
            // 
            // EditBarbero
            // 
            EditBarbero.FormattingEnabled = true;
            EditBarbero.Location = new Point(213, 170);
            EditBarbero.Name = "EditBarbero";
            EditBarbero.Size = new Size(217, 23);
            EditBarbero.TabIndex = 8;
            // 
            // EditTipoCorte
            // 
            EditTipoCorte.FormattingEnabled = true;
            EditTipoCorte.Location = new Point(213, 211);
            EditTipoCorte.Name = "EditTipoCorte";
            EditTipoCorte.Size = new Size(216, 23);
            EditTipoCorte.TabIndex = 9;
            // 
            // editCliente
            // 
            editCliente.FormattingEnabled = true;
            editCliente.Location = new Point(213, 253);
            editCliente.Name = "editCliente";
            editCliente.Size = new Size(216, 23);
            editCliente.TabIndex = 10;
            // 
            // dateTimeFecha
            // 
            dateTimeFecha.CustomFormat = "\"dd/MM/yyyy HH:mm\"";
            dateTimeFecha.Format = DateTimePickerFormat.Custom;
            dateTimeFecha.Location = new Point(213, 291);
            dateTimeFecha.Name = "dateTimeFecha";
            dateTimeFecha.ShowUpDown = true;
            dateTimeFecha.Size = new Size(217, 23);
            dateTimeFecha.TabIndex = 11;
            // 
            // button1
            // 
            button1.BackColor = Color.CornflowerBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(127, 364);
            button1.Name = "button1";
            button1.Size = new Size(272, 29);
            button1.TabIndex = 12;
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
            label2.Size = new Size(118, 15);
            label2.TabIndex = 13;
            label2.Text = "N_Turno seleccionado:";
            // 
            // idElegido
            // 
            idElegido.AutoSize = true;
            idElegido.Font = new Font("Times New Roman", 9F);
            idElegido.Location = new Point(133, 10);
            idElegido.Name = "idElegido";
            idElegido.Size = new Size(35, 15);
            idElegido.TabIndex = 14;
            idElegido.Text = "label7";
            // 
            // frmEditarTurno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(501, 405);
            Controls.Add(idElegido);
            Controls.Add(label2);
            Controls.Add(button1);
            Controls.Add(dateTimeFecha);
            Controls.Add(editCliente);
            Controls.Add(EditTipoCorte);
            Controls.Add(EditBarbero);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmEditarTurno";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditarTurno";
            Load += frmEditarTurno_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox EditBarbero;
        private ComboBox EditTipoCorte;
        private ComboBox editCliente;
        private DateTimePicker dateTimeFecha;
        private Button button1;
        private Label label2;
        private Label idElegido;
    }
}