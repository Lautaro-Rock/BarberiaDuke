namespace BarberiaProyect_Net
{
    partial class frmNewInsumo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewInsumo));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            NameBoxInsumo = new TextBox();
            MarcaBoxInsumo = new TextBox();
            FechaBoxInsumo = new DateTimePicker();
            NewInsumo = new Button();
            PrecioBoxInsumo = new NumericUpDown();
            StockBoxInsumo = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PrecioBoxInsumo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)StockBoxInsumo).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(214, 24);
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
            label1.Location = new Point(112, 104);
            label1.Name = "label1";
            label1.Size = new Size(254, 23);
            label1.TabIndex = 1;
            label1.Text = "Agregar nuevo insumo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(4, 167);
            label2.Name = "label2";
            label2.Size = new Size(172, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre del insumo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(112, 204);
            label3.Name = "label3";
            label3.Size = new Size(64, 18);
            label3.TabIndex = 3;
            label3.Text = "Precio:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label4.Location = new Point(113, 242);
            label4.Name = "label4";
            label4.Size = new Size(63, 18);
            label4.TabIndex = 4;
            label4.Text = "Marca:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label5.Location = new Point(28, 281);
            label5.Name = "label5";
            label5.Size = new Size(148, 18);
            label5.TabIndex = 5;
            label5.Text = "Stock Disponible:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label6.Location = new Point(24, 325);
            label6.Name = "label6";
            label6.Size = new Size(152, 18);
            label6.TabIndex = 6;
            label6.Text = "Fecha de ingreso:";
            // 
            // NameBoxInsumo
            // 
            NameBoxInsumo.Location = new Point(182, 167);
            NameBoxInsumo.Name = "NameBoxInsumo";
            NameBoxInsumo.Size = new Size(228, 23);
            NameBoxInsumo.TabIndex = 7;
            // 
            // MarcaBoxInsumo
            // 
            MarcaBoxInsumo.Location = new Point(182, 242);
            MarcaBoxInsumo.Name = "MarcaBoxInsumo";
            MarcaBoxInsumo.Size = new Size(228, 23);
            MarcaBoxInsumo.TabIndex = 9;
            // 
            // FechaBoxInsumo
            // 
            FechaBoxInsumo.CustomFormat = "\"yyyy-MM-dd\"";
            FechaBoxInsumo.Format = DateTimePickerFormat.Custom;
            FechaBoxInsumo.Location = new Point(182, 325);
            FechaBoxInsumo.Name = "FechaBoxInsumo";
            FechaBoxInsumo.Size = new Size(228, 23);
            FechaBoxInsumo.TabIndex = 11;
            // 
            // NewInsumo
            // 
            NewInsumo.BackColor = Color.Fuchsia;
            NewInsumo.FlatStyle = FlatStyle.Flat;
            NewInsumo.Font = new Font("Verdana", 12F, FontStyle.Bold);
            NewInsumo.Location = new Point(117, 378);
            NewInsumo.Name = "NewInsumo";
            NewInsumo.Size = new Size(254, 31);
            NewInsumo.TabIndex = 12;
            NewInsumo.Text = "Agregar nuevo producto";
            NewInsumo.UseVisualStyleBackColor = false;
            NewInsumo.Click += NewInsumo_Click;
            // 
            // PrecioBoxInsumo
            // 
            PrecioBoxInsumo.Location = new Point(182, 204);
            PrecioBoxInsumo.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            PrecioBoxInsumo.Name = "PrecioBoxInsumo";
            PrecioBoxInsumo.Size = new Size(228, 23);
            PrecioBoxInsumo.TabIndex = 14;
            // 
            // StockBoxInsumo
            // 
            StockBoxInsumo.Location = new Point(182, 282);
            StockBoxInsumo.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            StockBoxInsumo.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            StockBoxInsumo.Name = "StockBoxInsumo";
            StockBoxInsumo.Size = new Size(228, 23);
            StockBoxInsumo.TabIndex = 15;
            StockBoxInsumo.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // frmNewInsumo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 421);
            Controls.Add(StockBoxInsumo);
            Controls.Add(PrecioBoxInsumo);
            Controls.Add(NewInsumo);
            Controls.Add(FechaBoxInsumo);
            Controls.Add(MarcaBoxInsumo);
            Controls.Add(NameBoxInsumo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmNewInsumo";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNewInsumo";
            Load += frmNewInsumo_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)PrecioBoxInsumo).EndInit();
            ((System.ComponentModel.ISupportInitialize)StockBoxInsumo).EndInit();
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
        private TextBox NameBoxInsumo;
        private TextBox MarcaBoxInsumo;
        private DateTimePicker FechaBoxInsumo;
        private Button NewInsumo;
        private NumericUpDown PrecioBoxInsumo;
        private NumericUpDown StockBoxInsumo;
    }
}