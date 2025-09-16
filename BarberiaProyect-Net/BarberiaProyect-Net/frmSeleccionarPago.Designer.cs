namespace BarberiaProyect_Net
{
    partial class frmSeleccionarPago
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
            RadioEfectivo = new RadioButton();
            MercadoRadio = new RadioButton();
            OtroRadio = new RadioButton();
            SelectMetodo = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // RadioEfectivo
            // 
            RadioEfectivo.AutoSize = true;
            RadioEfectivo.Font = new Font("Verdana", 9F, FontStyle.Bold);
            RadioEfectivo.Location = new Point(28, 38);
            RadioEfectivo.Name = "RadioEfectivo";
            RadioEfectivo.Size = new Size(78, 18);
            RadioEfectivo.TabIndex = 0;
            RadioEfectivo.TabStop = true;
            RadioEfectivo.Text = "Efectivo";
            RadioEfectivo.UseVisualStyleBackColor = true;
            // 
            // MercadoRadio
            // 
            MercadoRadio.AutoSize = true;
            MercadoRadio.Font = new Font("Verdana", 9F, FontStyle.Bold);
            MercadoRadio.Location = new Point(133, 38);
            MercadoRadio.Name = "MercadoRadio";
            MercadoRadio.Size = new Size(117, 18);
            MercadoRadio.TabIndex = 1;
            MercadoRadio.TabStop = true;
            MercadoRadio.Text = "Mercado pago";
            MercadoRadio.UseVisualStyleBackColor = true;
            // 
            // OtroRadio
            // 
            OtroRadio.AutoSize = true;
            OtroRadio.Font = new Font("Verdana", 9F, FontStyle.Bold);
            OtroRadio.Location = new Point(269, 38);
            OtroRadio.Name = "OtroRadio";
            OtroRadio.Size = new Size(99, 18);
            OtroRadio.TabIndex = 2;
            OtroRadio.TabStop = true;
            OtroRadio.Text = "Otro medio";
            OtroRadio.UseVisualStyleBackColor = true;
            // 
            // SelectMetodo
            // 
            SelectMetodo.BackColor = Color.SpringGreen;
            SelectMetodo.FlatStyle = FlatStyle.Popup;
            SelectMetodo.Font = new Font("Verdana", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            SelectMetodo.Location = new Point(31, 164);
            SelectMetodo.Name = "SelectMetodo";
            SelectMetodo.Size = new Size(335, 33);
            SelectMetodo.TabIndex = 3;
            SelectMetodo.Text = "Seleccionar metodo de pago";
            SelectMetodo.UseVisualStyleBackColor = false;
            SelectMetodo.Click += SelectMetodo_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(RadioEfectivo);
            panel1.Controls.Add(MercadoRadio);
            panel1.Controls.Add(OtroRadio);
            panel1.Location = new Point(12, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(371, 100);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14.25F, FontStyle.Bold);
            label1.Location = new Point(116, 9);
            label1.Name = "label1";
            label1.Size = new Size(177, 23);
            label1.TabIndex = 5;
            label1.Text = "Medios de pago";
            // 
            // frmSeleccionarPago
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 209);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(SelectMetodo);
            Name = "frmSeleccionarPago";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmSeleccionarPago";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton RadioEfectivo;
        private RadioButton MercadoRadio;
        private RadioButton OtroRadio;
        private Button SelectMetodo;
        private Panel panel1;
        private Label label1;
    }
}