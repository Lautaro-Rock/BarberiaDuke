namespace BarberiaProyect_Net
{
    partial class SelectFiltroCliente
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
            comboClietes = new ComboBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            label1.Location = new Point(12, 49);
            label1.Name = "label1";
            label1.Size = new Size(149, 16);
            label1.TabIndex = 0;
            label1.Text = "Seleccionar cliente:";
            // 
            // comboClietes
            // 
            comboClietes.FormattingEnabled = true;
            comboClietes.Location = new Point(167, 46);
            comboClietes.Name = "comboClietes";
            comboClietes.Size = new Size(230, 23);
            comboClietes.TabIndex = 1;
            comboClietes.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(106, 95);
            button1.Name = "button1";
            button1.Size = new Size(230, 26);
            button1.TabIndex = 2;
            button1.Text = "Seleccionar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // SelectFiltroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(437, 133);
            Controls.Add(button1);
            Controls.Add(comboClietes);
            Controls.Add(label1);
            Name = "SelectFiltroCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SelectFiltroCliente";
            Load += SelectFiltroCliente_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboClietes;
        private Button button1;
    }
}