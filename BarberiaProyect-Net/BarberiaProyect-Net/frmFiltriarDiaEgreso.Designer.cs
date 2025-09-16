namespace BarberiaProyect_Net
{
    partial class frmFiltriarDiaEgreso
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
            button1 = new Button();
            TimeValue = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label1.Location = new Point(12, 45);
            label1.Name = "label1";
            label1.Size = new Size(129, 16);
            label1.TabIndex = 0;
            label1.Text = "Ingrese la fecha:";
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(88, 97);
            button1.Name = "button1";
            button1.Size = new Size(250, 30);
            button1.TabIndex = 1;
            button1.Text = "Seleccionar fecha";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // TimeValue
            // 
            TimeValue.CustomFormat = "\"dd/MM/yyyy\"";
            TimeValue.Format = DateTimePickerFormat.Custom;
            TimeValue.Location = new Point(147, 43);
            TimeValue.Name = "TimeValue";
            TimeValue.ShowUpDown = true;
            TimeValue.Size = new Size(256, 23);
            TimeValue.TabIndex = 2;
            // 
            // frmFiltriarDiaEgreso
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 139);
            Controls.Add(TimeValue);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "frmFiltriarDiaEgreso";
            Text = "frmFiltriarDiaEgreso";
            Load += frmFiltriarDiaEgreso_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
        private DateTimePicker TimeValue;
    }
}