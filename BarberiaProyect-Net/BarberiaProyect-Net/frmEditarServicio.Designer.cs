namespace BarberiaProyect_Net
{
    partial class frmEditarServicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarServicio));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            NombreServicio = new TextBox();
            button1 = new Button();
            label4 = new Label();
            IdSeleccionado = new Label();
            NumericService = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)NumericService).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(221, 37);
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
            label1.Location = new Point(166, 123);
            label1.Name = "label1";
            label1.Size = new Size(164, 23);
            label1.TabIndex = 1;
            label1.Text = "Editar servicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(36, 189);
            label2.Name = "label2";
            label2.Size = new Size(175, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre del servicio:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(51, 228);
            label3.Name = "label3";
            label3.Size = new Size(160, 18);
            label3.TabIndex = 3;
            label3.Text = "Precio del servicio:";
            // 
            // NombreServicio
            // 
            NombreServicio.Location = new Point(217, 188);
            NombreServicio.Name = "NombreServicio";
            NombreServicio.Size = new Size(226, 23);
            NombreServicio.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.Gold;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(116, 278);
            button1.Name = "button1";
            button1.Size = new Size(256, 28);
            button1.TabIndex = 6;
            button1.Text = "Editar ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 9F);
            label4.Location = new Point(12, 9);
            label4.Name = "label4";
            label4.Size = new Size(126, 15);
            label4.TabIndex = 7;
            label4.Text = "N_Servicio seleccionado:";
            // 
            // IdSeleccionado
            // 
            IdSeleccionado.AutoSize = true;
            IdSeleccionado.Font = new Font("Times New Roman", 9F);
            IdSeleccionado.Location = new Point(139, 10);
            IdSeleccionado.Name = "IdSeleccionado";
            IdSeleccionado.Size = new Size(35, 15);
            IdSeleccionado.TabIndex = 8;
            IdSeleccionado.Text = "label5";
            IdSeleccionado.Click += IdSeleccionado_Click;
            // 
            // NumericService
            // 
            NumericService.Location = new Point(217, 228);
            NumericService.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            NumericService.Name = "NumericService";
            NumericService.Size = new Size(226, 23);
            NumericService.TabIndex = 9;
            // 
            // frmEditarServicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 318);
            Controls.Add(NumericService);
            Controls.Add(IdSeleccionado);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(NombreServicio);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmEditarServicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditarServicio";
            Load += frmEditarServicio_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)NumericService).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NombreServicio;
        private Button button1;
        private Label label4;
        private Label IdSeleccionado;
        private NumericUpDown NumericService;
    }
}