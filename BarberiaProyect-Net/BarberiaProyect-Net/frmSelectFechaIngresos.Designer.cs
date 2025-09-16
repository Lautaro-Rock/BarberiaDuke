namespace BarberiaProyect_Net
{
    partial class frmSelectFechaIngresos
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
            DateBarberia = new DateTimePicker();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label1.Location = new Point(3, 53);
            label1.Name = "label1";
            label1.Size = new Size(140, 16);
            label1.TabIndex = 0;
            label1.Text = "Seleccionar fecha:";
            // 
            // DateBarberia
            // 
            DateBarberia.CustomFormat = "\"dd/MM/yyyy\"";
            DateBarberia.Format = DateTimePickerFormat.Custom;
            DateBarberia.Location = new Point(149, 51);
            DateBarberia.Name = "DateBarberia";
            DateBarberia.Size = new Size(253, 23);
            DateBarberia.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(83, 101);
            button1.Name = "button1";
            button1.Size = new Size(246, 29);
            button1.TabIndex = 2;
            button1.Text = "Seleccionar fecha";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // frmSelectFechaIngresos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 142);
            Controls.Add(button1);
            Controls.Add(DateBarberia);
            Controls.Add(label1);
            Name = "frmSelectFechaIngresos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSelectFechaIngresos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker DateBarberia;
        private Button button1;
    }
}