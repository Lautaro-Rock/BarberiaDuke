namespace BarberiaProyect_Net
{
    partial class frmMenuInsumos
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
            dgvInsumos = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvInsumos).BeginInit();
            SuspendLayout();
            // 
            // dgvInsumos
            // 
            dgvInsumos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInsumos.Location = new Point(22, 22);
            dgvInsumos.Name = "dgvInsumos";
            dgvInsumos.Size = new Size(853, 351);
            dgvInsumos.TabIndex = 0;
            dgvInsumos.CellContentClick += dgvInsumos_CellContentClick;
            dgvInsumos.SelectionChanged += dgvInsumos_SelectionChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Fuchsia;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(12, 405);
            button1.Name = "button1";
            button1.Size = new Size(132, 32);
            button1.TabIndex = 1;
            button1.Text = "Refrescar Lista";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Fuchsia;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button2.Location = new Point(259, 405);
            button2.Name = "button2";
            button2.Size = new Size(132, 32);
            button2.TabIndex = 2;
            button2.Text = "Nuevo insumo";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Fuchsia;
            button3.FlatAppearance.BorderSize = 2;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button3.Location = new Point(516, 405);
            button3.Name = "button3";
            button3.Size = new Size(132, 32);
            button3.TabIndex = 3;
            button3.Text = "Editar Insumo";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Fuchsia;
            button5.FlatAppearance.BorderSize = 2;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button5.Location = new Point(753, 405);
            button5.Name = "button5";
            button5.Size = new Size(132, 32);
            button5.TabIndex = 5;
            button5.Text = "Reporte";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // frmMenuInsumos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(902, 449);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvInsumos);
            Name = "frmMenuInsumos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenuInsumos";
            Load += frmMenuInsumos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvInsumos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvInsumos;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button5;
    }
}