namespace BarberiaProyect_Net
{
    partial class frmFiltrarDesdeHastaEgreso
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
            TimeDesde = new DateTimePicker();
            TimeHasta = new DateTimePicker();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label1.Location = new Point(12, 49);
            label1.Name = "label1";
            label1.Size = new Size(144, 16);
            label1.TabIndex = 0;
            label1.Text = "Seleccionar desde:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label2.Location = new Point(15, 97);
            label2.Name = "label2";
            label2.Size = new Size(141, 16);
            label2.TabIndex = 1;
            label2.Text = "Seleccionar hasta:";
            // 
            // TimeDesde
            // 
            TimeDesde.CustomFormat = "\"dd/MM/yyyy\"";
            TimeDesde.Format = DateTimePickerFormat.Custom;
            TimeDesde.Location = new Point(162, 46);
            TimeDesde.Name = "TimeDesde";
            TimeDesde.Size = new Size(227, 23);
            TimeDesde.TabIndex = 2;
            // 
            // TimeHasta
            // 
            TimeHasta.CustomFormat = "\"dd/MM/yyyy\"";
            TimeHasta.Format = DateTimePickerFormat.Custom;
            TimeHasta.Location = new Point(162, 94);
            TimeHasta.Name = "TimeHasta";
            TimeHasta.Size = new Size(227, 23);
            TimeHasta.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(71, 146);
            button1.Name = "button1";
            button1.Size = new Size(263, 28);
            button1.TabIndex = 4;
            button1.Text = "Seleccionar rango";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // frmFiltrarDesdeHastaEgreso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(401, 186);
            Controls.Add(button1);
            Controls.Add(TimeHasta);
            Controls.Add(TimeDesde);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmFiltrarDesdeHastaEgreso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmFiltrarDesdeHastaEgreso";
            Load += frmFiltrarDesdeHastaEgreso_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker TimeDesde;
        private DateTimePicker TimeHasta;
        private Button button1;
    }
}