namespace BarberiaProyect_Net
{
    partial class MenuBarberosDisp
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
            dgvDateBarberos = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            FalseUser = new Button();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDateBarberos).BeginInit();
            SuspendLayout();
            // 
            // dgvDateBarberos
            // 
            dgvDateBarberos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDateBarberos.Location = new Point(23, 28);
            dgvDateBarberos.Name = "dgvDateBarberos";
            dgvDateBarberos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDateBarberos.Size = new Size(848, 349);
            dgvDateBarberos.TabIndex = 0;
            dgvDateBarberos.SelectionChanged += dgvDateBarberos_SelectionChanged;
            // 
            // button1
            // 
            button1.BackColor = Color.Crimson;
            button1.FlatAppearance.BorderSize = 2;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(12, 406);
            button1.Name = "button1";
            button1.Size = new Size(132, 32);
            button1.TabIndex = 1;
            button1.Text = "Refrescar Lista";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Crimson;
            button2.FlatAppearance.BorderSize = 2;
            button2.FlatStyle = FlatStyle.Popup;
            button2.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(194, 406);
            button2.Name = "button2";
            button2.Size = new Size(132, 32);
            button2.TabIndex = 2;
            button2.Text = "Nuevo Barbero";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Crimson;
            button3.FlatAppearance.BorderSize = 2;
            button3.FlatStyle = FlatStyle.Popup;
            button3.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(375, 406);
            button3.Name = "button3";
            button3.Size = new Size(132, 32);
            button3.TabIndex = 3;
            button3.Text = "Editar Barbero";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // FalseUser
            // 
            FalseUser.BackColor = Color.Crimson;
            FalseUser.FlatAppearance.BorderSize = 2;
            FalseUser.FlatStyle = FlatStyle.Popup;
            FalseUser.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            FalseUser.ForeColor = Color.Black;
            FalseUser.Location = new Point(561, 406);
            FalseUser.Name = "FalseUser";
            FalseUser.Size = new Size(132, 32);
            FalseUser.TabIndex = 4;
            FalseUser.Text = "Inabilitar";
            FalseUser.UseVisualStyleBackColor = false;
            FalseUser.Click += FalseUser_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.Crimson;
            button5.FlatAppearance.BorderSize = 2;
            button5.FlatStyle = FlatStyle.Popup;
            button5.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            button5.ForeColor = Color.Black;
            button5.Location = new Point(756, 406);
            button5.Name = "button5";
            button5.Size = new Size(132, 32);
            button5.TabIndex = 5;
            button5.Text = "Reporte";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // MenuBarberosDisp
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 450);
            Controls.Add(button5);
            Controls.Add(FalseUser);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dgvDateBarberos);
            Name = "MenuBarberosDisp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MenuBarberosDisp";
            Load += MenuBarberosDisp_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDateBarberos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDateBarberos;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button FalseUser;
        private Button button5;
    }
}