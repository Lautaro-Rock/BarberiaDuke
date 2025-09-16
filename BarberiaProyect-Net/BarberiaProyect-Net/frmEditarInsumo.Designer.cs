namespace BarberiaProyect_Net
{
    partial class frmEditarInsumo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmEditarInsumo));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            EditInsumoNombre = new TextBox();
            EditInsumoMarca = new TextBox();
            EditInsumoPrecio = new NumericUpDown();
            EditInsumoStock = new NumericUpDown();
            EditInsumoFecha = new DateTimePicker();
            button1 = new Button();
            label7 = new Label();
            idSelect = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EditInsumoPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)EditInsumoStock).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(224, 31);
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
            label1.Location = new Point(176, 109);
            label1.Name = "label1";
            label1.Size = new Size(160, 23);
            label1.TabIndex = 1;
            label1.Text = "Editar insumo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(35, 158);
            label2.Name = "label2";
            label2.Size = new Size(143, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre insumo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(44, 197);
            label3.Name = "label3";
            label3.Size = new Size(131, 18);
            label3.TabIndex = 3;
            label3.Text = "Marca Insumo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(43, 241);
            label4.Name = "label4";
            label4.Size = new Size(132, 18);
            label4.TabIndex = 4;
            label4.Text = "Precio Insumo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label5.Location = new Point(45, 280);
            label5.Name = "label5";
            label5.Size = new Size(133, 18);
            label5.TabIndex = 5;
            label5.Text = "Stock Insumo: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label6.Location = new Point(21, 322);
            label6.Name = "label6";
            label6.Size = new Size(157, 18);
            label6.TabIndex = 6;
            label6.Text = "Fecha de ingreso: ";
            // 
            // EditInsumoNombre
            // 
            EditInsumoNombre.Location = new Point(184, 158);
            EditInsumoNombre.Name = "EditInsumoNombre";
            EditInsumoNombre.Size = new Size(247, 23);
            EditInsumoNombre.TabIndex = 7;
            // 
            // EditInsumoMarca
            // 
            EditInsumoMarca.Location = new Point(184, 197);
            EditInsumoMarca.Name = "EditInsumoMarca";
            EditInsumoMarca.Size = new Size(247, 23);
            EditInsumoMarca.TabIndex = 8;
            // 
            // EditInsumoPrecio
            // 
            EditInsumoPrecio.Location = new Point(184, 241);
            EditInsumoPrecio.Maximum = new decimal(new int[] { 1316134912, 2328, 0, 0 });
            EditInsumoPrecio.Name = "EditInsumoPrecio";
            EditInsumoPrecio.Size = new Size(247, 23);
            EditInsumoPrecio.TabIndex = 9;
            // 
            // EditInsumoStock
            // 
            EditInsumoStock.Location = new Point(184, 281);
            EditInsumoStock.Maximum = new decimal(new int[] { 276447232, 23283, 0, 0 });
            EditInsumoStock.Name = "EditInsumoStock";
            EditInsumoStock.Size = new Size(247, 23);
            EditInsumoStock.TabIndex = 10;
            EditInsumoStock.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // EditInsumoFecha
            // 
            EditInsumoFecha.Format = DateTimePickerFormat.Custom;
            EditInsumoFecha.Location = new Point(184, 322);
            EditInsumoFecha.Name = "EditInsumoFecha";
            EditInsumoFecha.Size = new Size(247, 23);
            EditInsumoFecha.TabIndex = 11;
            // 
            // button1
            // 
            button1.BackColor = Color.Fuchsia;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Verdana", 12F, FontStyle.Bold);
            button1.Location = new Point(151, 382);
            button1.Name = "button1";
            button1.Size = new Size(217, 27);
            button1.TabIndex = 12;
            button1.Text = "Editar ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 9F);
            label7.Location = new Point(12, 8);
            label7.Name = "label7";
            label7.Size = new Size(138, 15);
            label7.TabIndex = 13;
            label7.Text = "Id del insumo seleccionado:";
            // 
            // idSelect
            // 
            idSelect.AutoSize = true;
            idSelect.Font = new Font("Times New Roman", 9F);
            idSelect.Location = new Point(152, 9);
            idSelect.Name = "idSelect";
            idSelect.Size = new Size(35, 15);
            idSelect.TabIndex = 14;
            idSelect.Text = "label8";
            idSelect.Click += idSelect_Click;
            // 
            // frmEditarInsumo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(486, 421);
            Controls.Add(idSelect);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(EditInsumoFecha);
            Controls.Add(EditInsumoStock);
            Controls.Add(EditInsumoPrecio);
            Controls.Add(EditInsumoMarca);
            Controls.Add(EditInsumoNombre);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmEditarInsumo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmEditarInsumo";
            Load += frmEditarInsumo_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)EditInsumoPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)EditInsumoStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox EditInsumoNombre;
        private TextBox EditInsumoMarca;
        private NumericUpDown EditInsumoPrecio;
        private NumericUpDown EditInsumoStock;
        private DateTimePicker EditInsumoFecha;
        private Button button1;
        private Label label7;
        private Label idSelect;
    }
}