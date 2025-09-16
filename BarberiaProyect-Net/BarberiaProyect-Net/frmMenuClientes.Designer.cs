namespace BarberiaProyect_Net
{
    partial class frmMenuClientes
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
            dgvDatosClientes = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            EditButtonCliente = new Button();
            button4 = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatosClientes).BeginInit();
            SuspendLayout();
            // 
            // dgvDatosClientes
            // 
            dgvDatosClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatosClientes.Location = new Point(25, 22);
            dgvDatosClientes.Name = "dgvDatosClientes";
            dgvDatosClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatosClientes.Size = new Size(848, 349);
            dgvDatosClientes.TabIndex = 0;
            dgvDatosClientes.CellContentClick += dgvDatosClientes_CellContentClick;
            dgvDatosClientes.SelectionChanged += dgvDatosClientes_SelectionChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.DeepSkyBlue;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(12, 406);
            button1.Name = "button1";
            button1.Size = new Size(132, 32);
            button1.TabIndex = 1;
            button1.Text = "Refrescar lista";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DeepSkyBlue;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button2.Location = new Point(190, 406);
            button2.Name = "button2";
            button2.Size = new Size(132, 32);
            button2.TabIndex = 2;
            button2.Text = "Nuevo cliente";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // EditButtonCliente
            // 
            EditButtonCliente.BackColor = Color.DeepSkyBlue;
            EditButtonCliente.FlatAppearance.BorderSize = 2;
            EditButtonCliente.FlatStyle = FlatStyle.Popup;
            EditButtonCliente.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            EditButtonCliente.Location = new Point(375, 406);
            EditButtonCliente.Name = "EditButtonCliente";
            EditButtonCliente.Size = new Size(132, 32);
            EditButtonCliente.TabIndex = 3;
            EditButtonCliente.Text = "Editar cliente";
            EditButtonCliente.UseVisualStyleBackColor = false;
            EditButtonCliente.Click += EditButtonCliente_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.DeepSkyBlue;
            button4.FlatAppearance.BorderSize = 2;
            button4.FlatStyle = FlatStyle.Popup;
            button4.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button4.Location = new Point(563, 406);
            button4.Name = "button4";
            button4.Size = new Size(132, 32);
            button4.TabIndex = 4;
            button4.Text = "Baja cliente";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.DeepSkyBlue;
            button5.FlatAppearance.BorderSize = 2;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button5.Location = new Point(738, 406);
            button5.Name = "button5";
            button5.Size = new Size(131, 32);
            button5.TabIndex = 5;
            button5.Text = "Reporte";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // frmMenuClientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(897, 450);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(EditButtonCliente);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvDatosClientes);
            Name = "frmMenuClientes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenuClientes";
            Load += frmMenuClientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatosClientes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDatosClientes;
        private Button button1;
        private Button button2;
        private Button EditButtonCliente;
        private Button button4;
        private Button button5;
    }
}