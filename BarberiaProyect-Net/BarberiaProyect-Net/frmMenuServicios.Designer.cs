namespace BarberiaProyect_Net
{
    partial class frmMenuServicios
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
            dgvDatoServicios = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatoServicios).BeginInit();
            SuspendLayout();
            // 
            // dgvDatoServicios
            // 
            dgvDatoServicios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatoServicios.Location = new Point(23, 22);
            dgvDatoServicios.Name = "dgvDatoServicios";
            dgvDatoServicios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatoServicios.Size = new Size(854, 339);
            dgvDatoServicios.TabIndex = 0;
            dgvDatoServicios.SelectionChanged += dgvDatoServicios_SelectionChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Gold;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.Location = new Point(12, 397);
            button1.Name = "button1";
            button1.Size = new Size(132, 32);
            button1.TabIndex = 1;
            button1.Text = "Refrescar Lista";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Gold;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button2.Location = new Point(198, 397);
            button2.Name = "button2";
            button2.Size = new Size(132, 32);
            button2.TabIndex = 2;
            button2.Text = "Agregar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Gold;
            button3.FlatAppearance.BorderSize = 2;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button3.Location = new Point(386, 397);
            button3.Name = "button3";
            button3.Size = new Size(132, 32);
            button3.TabIndex = 3;
            button3.Text = "Editar";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Gold;
            button4.FlatAppearance.BorderSize = 2;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button4.Location = new Point(757, 397);
            button4.Name = "button4";
            button4.Size = new Size(132, 32);
            button4.TabIndex = 4;
            button4.Text = "Reporte";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Gold;
            button5.FlatAppearance.BorderSize = 2;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button5.Location = new Point(572, 397);
            button5.Name = "button5";
            button5.Size = new Size(132, 32);
            button5.TabIndex = 5;
            button5.Text = "Dar de baja";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // frmMenuServicios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 449);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvDatoServicios);
            Name = "frmMenuServicios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenuServicios";
            Load += frmMenuServicios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatoServicios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDatoServicios;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
    }
}