namespace BarberiaProyect_Net
{
    partial class frmIngresosDesdeHasta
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
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            FechaDos = new DateTimePicker();
            FechaUno = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label1.Location = new Point(2, 59);
            label1.Name = "label1";
            label1.Size = new Size(144, 16);
            label1.TabIndex = 0;
            label1.Text = "Seleccionar desde:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label2.Location = new Point(4, 98);
            label2.Name = "label2";
            label2.Size = new Size(141, 16);
            label2.TabIndex = 1;
            label2.Text = "Seleccionar hasta:";
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(73, 143);
            button1.Name = "button1";
            button1.Size = new Size(255, 28);
            button1.TabIndex = 2;
            button1.Text = "Seleccionar fecha";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // FechaDos
            // 
            FechaDos.CustomFormat = "\"dd/MM/yyyy\"";
            FechaDos.Format = DateTimePickerFormat.Custom;
            FechaDos.Location = new Point(150, 94);
            FechaDos.Name = "FechaDos";
            FechaDos.Size = new Size(240, 23);
            FechaDos.TabIndex = 3;
            // 
            // FechaUno
            // 
            FechaUno.CustomFormat = "\"dd/MM/yyyy\"";
            FechaUno.Format = DateTimePickerFormat.Custom;
            FechaUno.Location = new Point(150, 56);
            FechaUno.Name = "FechaUno";
            FechaUno.Size = new Size(240, 23);
            FechaUno.TabIndex = 4;
            // 
            // frmIngresosDesdeHasta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 183);
            Controls.Add(FechaUno);
            Controls.Add(FechaDos);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmIngresosDesdeHasta";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmIngresosDesdeHasta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button button1;
        private DateTimePicker FechaDos;
        private DateTimePicker FechaUno;
    }
}