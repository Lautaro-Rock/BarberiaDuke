namespace BarberiaProyect_Net
{
    partial class frmNewServicio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewServicio));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ServicioBoxNombre = new TextBox();
            ServicioPrecioBox = new NumericUpDown();
            AgregarServicioNew = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ServicioPrecioBox).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(216, 32);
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
            label1.Location = new Point(162, 115);
            label1.Name = "label1";
            label1.Size = new Size(168, 23);
            label1.TabIndex = 1;
            label1.Text = "Nuevo servicio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label2.Location = new Point(22, 187);
            label2.Name = "label2";
            label2.Size = new Size(175, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre del servicio:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Bold);
            label3.Location = new Point(37, 227);
            label3.Name = "label3";
            label3.Size = new Size(160, 18);
            label3.TabIndex = 3;
            label3.Text = "Precio del servicio:";
            // 
            // ServicioBoxNombre
            // 
            ServicioBoxNombre.Location = new Point(203, 185);
            ServicioBoxNombre.Name = "ServicioBoxNombre";
            ServicioBoxNombre.Size = new Size(228, 23);
            ServicioBoxNombre.TabIndex = 4;
            // 
            // ServicioPrecioBox
            // 
            ServicioPrecioBox.Location = new Point(204, 225);
            ServicioPrecioBox.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            ServicioPrecioBox.Name = "ServicioPrecioBox";
            ServicioPrecioBox.Size = new Size(227, 23);
            ServicioPrecioBox.TabIndex = 5;
            ServicioPrecioBox.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // AgregarServicioNew
            // 
            AgregarServicioNew.BackColor = Color.Gold;
            AgregarServicioNew.FlatStyle = FlatStyle.Flat;
            AgregarServicioNew.Font = new Font("Verdana", 12F, FontStyle.Bold);
            AgregarServicioNew.Location = new Point(117, 277);
            AgregarServicioNew.Name = "AgregarServicioNew";
            AgregarServicioNew.Size = new Size(237, 29);
            AgregarServicioNew.TabIndex = 6;
            AgregarServicioNew.Text = "Agregar Servicio";
            AgregarServicioNew.UseVisualStyleBackColor = false;
            AgregarServicioNew.Click += AgregarServicioNew_Click;
            // 
            // frmNewServicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(468, 318);
            Controls.Add(AgregarServicioNew);
            Controls.Add(ServicioPrecioBox);
            Controls.Add(ServicioBoxNombre);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "frmNewServicio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmNewServicio";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)ServicioPrecioBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox ServicioBoxNombre;
        private NumericUpDown ServicioPrecioBox;
        private Button AgregarServicioNew;
    }
}