namespace BarberiaProyect_Net
{
    partial class frmMenuIngresos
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
            components = new System.ComponentModel.Container();
            dgvIngresosList = new DataGridView();
            menuStrip1 = new MenuStrip();
            ingresosToolStripMenuItem = new ToolStripMenuItem();
            ingresosSemanalesToolStripMenuItem = new ToolStripMenuItem();
            ingresosMensualesToolStripMenuItem = new ToolStripMenuItem();
            ingresosAnualesToolStripMenuItem = new ToolStripMenuItem();
            seleccionarFechaToolStripMenuItem1 = new ToolStripMenuItem();
            seleccioanarRangoDeFechaToolStripMenuItem = new ToolStripMenuItem();
            clientesToolStripMenuItem = new ToolStripMenuItem();
            corteRegistradosEstaSemanaToolStripMenuItem = new ToolStripMenuItem();
            atencionMensualToolStripMenuItem = new ToolStripMenuItem();
            filtrarPorClienteToolStripMenuItem = new ToolStripMenuItem();
            egresosToolStripMenuItem = new ToolStripMenuItem();
            insumosSemanalesToolStripMenuItem = new ToolStripMenuItem();
            agresosMensualesToolStripMenuItem = new ToolStripMenuItem();
            egresosAnualesToolStripMenuItem = new ToolStripMenuItem();
            seleccionarFechaToolStripMenuItem = new ToolStripMenuItem();
            seleccionarRangoDeFechaToolStripMenuItem = new ToolStripMenuItem();
            tipoDeIngresosToolStripMenuItem = new ToolStripMenuItem();
            ingresoSemanalToolStripMenuItem = new ToolStripMenuItem();
            ingresoMensualToolStripMenuItem = new ToolStripMenuItem();
            ingresosPorBarberoToolStripMenuItem = new ToolStripMenuItem();
            ingresoSemanalToolStripMenuItem1 = new ToolStripMenuItem();
            ingresoMensualToolStripMenuItem1 = new ToolStripMenuItem();
            reporteToolStripMenuItem = new ToolStripMenuItem();
            generarExcelToolStripMenuItem = new ToolStripMenuItem();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)dgvIngresosList).BeginInit();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // dgvIngresosList
            // 
            dgvIngresosList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngresosList.Location = new Point(27, 48);
            dgvIngresosList.Name = "dgvIngresosList";
            dgvIngresosList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresosList.Size = new Size(848, 359);
            dgvIngresosList.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.SpringGreen;
            menuStrip1.Font = new Font("Verdana", 9.75F, FontStyle.Bold);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ingresosToolStripMenuItem, clientesToolStripMenuItem, egresosToolStripMenuItem, tipoDeIngresosToolStripMenuItem, ingresosPorBarberoToolStripMenuItem, reporteToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 2, 0, 5);
            menuStrip1.Size = new Size(901, 27);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // ingresosToolStripMenuItem
            // 
            ingresosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ingresosSemanalesToolStripMenuItem, ingresosMensualesToolStripMenuItem, ingresosAnualesToolStripMenuItem, seleccionarFechaToolStripMenuItem1, seleccioanarRangoDeFechaToolStripMenuItem });
            ingresosToolStripMenuItem.Name = "ingresosToolStripMenuItem";
            ingresosToolStripMenuItem.Size = new Size(83, 20);
            ingresosToolStripMenuItem.Text = "Ingresos";
            // 
            // ingresosSemanalesToolStripMenuItem
            // 
            ingresosSemanalesToolStripMenuItem.Name = "ingresosSemanalesToolStripMenuItem";
            ingresosSemanalesToolStripMenuItem.Size = new Size(270, 22);
            ingresosSemanalesToolStripMenuItem.Text = "Ingresos semanales";
            ingresosSemanalesToolStripMenuItem.Click += ingresosSemanalesToolStripMenuItem_Click;
            // 
            // ingresosMensualesToolStripMenuItem
            // 
            ingresosMensualesToolStripMenuItem.Name = "ingresosMensualesToolStripMenuItem";
            ingresosMensualesToolStripMenuItem.Size = new Size(270, 22);
            ingresosMensualesToolStripMenuItem.Text = "Ingresos mensuales";
            ingresosMensualesToolStripMenuItem.Click += ingresosMensualesToolStripMenuItem_Click;
            // 
            // ingresosAnualesToolStripMenuItem
            // 
            ingresosAnualesToolStripMenuItem.Name = "ingresosAnualesToolStripMenuItem";
            ingresosAnualesToolStripMenuItem.Size = new Size(270, 22);
            ingresosAnualesToolStripMenuItem.Text = "Ingresos anuales";
            ingresosAnualesToolStripMenuItem.Click += ingresosAnualesToolStripMenuItem_Click;
            // 
            // seleccionarFechaToolStripMenuItem1
            // 
            seleccionarFechaToolStripMenuItem1.Name = "seleccionarFechaToolStripMenuItem1";
            seleccionarFechaToolStripMenuItem1.Size = new Size(270, 22);
            seleccionarFechaToolStripMenuItem1.Text = "Seleccionar fecha";
            seleccionarFechaToolStripMenuItem1.Click += seleccionarFechaToolStripMenuItem1_Click;
            // 
            // seleccioanarRangoDeFechaToolStripMenuItem
            // 
            seleccioanarRangoDeFechaToolStripMenuItem.Name = "seleccioanarRangoDeFechaToolStripMenuItem";
            seleccioanarRangoDeFechaToolStripMenuItem.Size = new Size(270, 22);
            seleccioanarRangoDeFechaToolStripMenuItem.Text = "Seleccionar rango de fecha";
            seleccioanarRangoDeFechaToolStripMenuItem.Click += seleccioanarRangoDeFechaToolStripMenuItem_Click;
            // 
            // clientesToolStripMenuItem
            // 
            clientesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { corteRegistradosEstaSemanaToolStripMenuItem, atencionMensualToolStripMenuItem, filtrarPorClienteToolStripMenuItem });
            clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            clientesToolStripMenuItem.Size = new Size(78, 20);
            clientesToolStripMenuItem.Text = "Clientes";
            // 
            // corteRegistradosEstaSemanaToolStripMenuItem
            // 
            corteRegistradosEstaSemanaToolStripMenuItem.Name = "corteRegistradosEstaSemanaToolStripMenuItem";
            corteRegistradosEstaSemanaToolStripMenuItem.Size = new Size(216, 22);
            corteRegistradosEstaSemanaToolStripMenuItem.Text = "Clientes semanales";
            corteRegistradosEstaSemanaToolStripMenuItem.Click += corteRegistradosEstaSemanaToolStripMenuItem_Click;
            // 
            // atencionMensualToolStripMenuItem
            // 
            atencionMensualToolStripMenuItem.Name = "atencionMensualToolStripMenuItem";
            atencionMensualToolStripMenuItem.Size = new Size(216, 22);
            atencionMensualToolStripMenuItem.Text = "Atencion Mensual";
            atencionMensualToolStripMenuItem.Click += atencionMensualToolStripMenuItem_Click;
            // 
            // filtrarPorClienteToolStripMenuItem
            // 
            filtrarPorClienteToolStripMenuItem.Name = "filtrarPorClienteToolStripMenuItem";
            filtrarPorClienteToolStripMenuItem.Size = new Size(216, 22);
            filtrarPorClienteToolStripMenuItem.Text = "Filtrar por cliente";
            filtrarPorClienteToolStripMenuItem.Click += filtrarPorClienteToolStripMenuItem_Click;
            // 
            // egresosToolStripMenuItem
            // 
            egresosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { insumosSemanalesToolStripMenuItem, agresosMensualesToolStripMenuItem, egresosAnualesToolStripMenuItem, seleccionarFechaToolStripMenuItem, seleccionarRangoDeFechaToolStripMenuItem });
            egresosToolStripMenuItem.Name = "egresosToolStripMenuItem";
            egresosToolStripMenuItem.Size = new Size(77, 20);
            egresosToolStripMenuItem.Text = "Egresos";
            // 
            // insumosSemanalesToolStripMenuItem
            // 
            insumosSemanalesToolStripMenuItem.Name = "insumosSemanalesToolStripMenuItem";
            insumosSemanalesToolStripMenuItem.Size = new Size(270, 22);
            insumosSemanalesToolStripMenuItem.Text = "Egresos semanales";
            insumosSemanalesToolStripMenuItem.Click += insumosSemanalesToolStripMenuItem_Click;
            // 
            // agresosMensualesToolStripMenuItem
            // 
            agresosMensualesToolStripMenuItem.Name = "agresosMensualesToolStripMenuItem";
            agresosMensualesToolStripMenuItem.Size = new Size(270, 22);
            agresosMensualesToolStripMenuItem.Text = "Egresos mensuales";
            agresosMensualesToolStripMenuItem.Click += agresosMensualesToolStripMenuItem_Click;
            // 
            // egresosAnualesToolStripMenuItem
            // 
            egresosAnualesToolStripMenuItem.Name = "egresosAnualesToolStripMenuItem";
            egresosAnualesToolStripMenuItem.Size = new Size(270, 22);
            egresosAnualesToolStripMenuItem.Text = "Egresos anuales";
            egresosAnualesToolStripMenuItem.Click += egresosAnualesToolStripMenuItem_Click;
            // 
            // seleccionarFechaToolStripMenuItem
            // 
            seleccionarFechaToolStripMenuItem.Name = "seleccionarFechaToolStripMenuItem";
            seleccionarFechaToolStripMenuItem.Size = new Size(270, 22);
            seleccionarFechaToolStripMenuItem.Text = "Seleccionar fecha";
            seleccionarFechaToolStripMenuItem.Click += seleccionarFechaToolStripMenuItem_Click;
            // 
            // seleccionarRangoDeFechaToolStripMenuItem
            // 
            seleccionarRangoDeFechaToolStripMenuItem.Name = "seleccionarRangoDeFechaToolStripMenuItem";
            seleccionarRangoDeFechaToolStripMenuItem.Size = new Size(270, 22);
            seleccionarRangoDeFechaToolStripMenuItem.Text = "Seleccionar rango de fecha";
            seleccionarRangoDeFechaToolStripMenuItem.Click += seleccionarRangoDeFechaToolStripMenuItem_Click;
            // 
            // tipoDeIngresosToolStripMenuItem
            // 
            tipoDeIngresosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ingresoSemanalToolStripMenuItem, ingresoMensualToolStripMenuItem });
            tipoDeIngresosToolStripMenuItem.Name = "tipoDeIngresosToolStripMenuItem";
            tipoDeIngresosToolStripMenuItem.Size = new Size(137, 20);
            tipoDeIngresosToolStripMenuItem.Text = "Tipo de ingresos";
            // 
            // ingresoSemanalToolStripMenuItem
            // 
            ingresoSemanalToolStripMenuItem.Name = "ingresoSemanalToolStripMenuItem";
            ingresoSemanalToolStripMenuItem.Size = new Size(196, 22);
            ingresoSemanalToolStripMenuItem.Text = "Ingreso semanal";
            ingresoSemanalToolStripMenuItem.Click += ingresoSemanalToolStripMenuItem_Click;
            // 
            // ingresoMensualToolStripMenuItem
            // 
            ingresoMensualToolStripMenuItem.Name = "ingresoMensualToolStripMenuItem";
            ingresoMensualToolStripMenuItem.Size = new Size(196, 22);
            ingresoMensualToolStripMenuItem.Text = "Ingreso mensual";
            ingresoMensualToolStripMenuItem.Click += ingresoMensualToolStripMenuItem_Click;
            // 
            // ingresosPorBarberoToolStripMenuItem
            // 
            ingresosPorBarberoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ingresoSemanalToolStripMenuItem1, ingresoMensualToolStripMenuItem1 });
            ingresosPorBarberoToolStripMenuItem.Name = "ingresosPorBarberoToolStripMenuItem";
            ingresosPorBarberoToolStripMenuItem.Size = new Size(172, 20);
            ingresosPorBarberoToolStripMenuItem.Text = "Ingresos por barbero";
            // 
            // ingresoSemanalToolStripMenuItem1
            // 
            ingresoSemanalToolStripMenuItem1.Name = "ingresoSemanalToolStripMenuItem1";
            ingresoSemanalToolStripMenuItem1.Size = new Size(196, 22);
            ingresoSemanalToolStripMenuItem1.Text = "Ingreso semanal";
            ingresoSemanalToolStripMenuItem1.Click += ingresoSemanalToolStripMenuItem1_Click;
            // 
            // ingresoMensualToolStripMenuItem1
            // 
            ingresoMensualToolStripMenuItem1.Name = "ingresoMensualToolStripMenuItem1";
            ingresoMensualToolStripMenuItem1.Size = new Size(196, 22);
            ingresoMensualToolStripMenuItem1.Text = "Ingreso mensual";
            ingresoMensualToolStripMenuItem1.Click += ingresoMensualToolStripMenuItem1_Click;
            // 
            // reporteToolStripMenuItem
            // 
            reporteToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { generarExcelToolStripMenuItem });
            reporteToolStripMenuItem.Name = "reporteToolStripMenuItem";
            reporteToolStripMenuItem.Size = new Size(76, 20);
            reporteToolStripMenuItem.Text = "Reporte";
            // 
            // generarExcelToolStripMenuItem
            // 
            generarExcelToolStripMenuItem.Name = "generarExcelToolStripMenuItem";
            generarExcelToolStripMenuItem.Size = new Size(175, 22);
            generarExcelToolStripMenuItem.Text = "Generar Excel";
            generarExcelToolStripMenuItem.Click += generarExcelToolStripMenuItem_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmMenuIngresos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 431);
            Controls.Add(dgvIngresosList);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmMenuIngresos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmMenuIngresos";
            Load += frmMenuIngresos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvIngresosList).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvIngresosList;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ingresosToolStripMenuItem;
        private ToolStripMenuItem ingresosSemanalesToolStripMenuItem;
        private ToolStripMenuItem ingresosMensualesToolStripMenuItem;
        private ToolStripMenuItem ingresosAnualesToolStripMenuItem;
        private ToolStripMenuItem seleccionarFechaToolStripMenuItem1;
        private ToolStripMenuItem seleccioanarRangoDeFechaToolStripMenuItem;
        private ToolStripMenuItem clientesToolStripMenuItem;
        private ToolStripMenuItem corteRegistradosEstaSemanaToolStripMenuItem;
        private ToolStripMenuItem atencionMensualToolStripMenuItem;
        private ToolStripMenuItem egresosToolStripMenuItem;
        private ToolStripMenuItem insumosSemanalesToolStripMenuItem;
        private ToolStripMenuItem agresosMensualesToolStripMenuItem;
        private ToolStripMenuItem egresosAnualesToolStripMenuItem;
        private ToolStripMenuItem seleccionarFechaToolStripMenuItem;
        private ToolStripMenuItem seleccionarRangoDeFechaToolStripMenuItem;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private ToolStripMenuItem filtrarPorClienteToolStripMenuItem;
        private ToolStripMenuItem reporteToolStripMenuItem;
        private ToolStripMenuItem generarExcelToolStripMenuItem;
        private ErrorProvider errorProvider1;
        private ToolStripMenuItem tipoDeIngresosToolStripMenuItem;
        private ToolStripMenuItem ingresoSemanalToolStripMenuItem;
        private ToolStripMenuItem ingresoMensualToolStripMenuItem;
        private ToolStripMenuItem ingresosPorBarberoToolStripMenuItem;
        private ToolStripMenuItem ingresoSemanalToolStripMenuItem1;
        private ToolStripMenuItem ingresoMensualToolStripMenuItem1;
    }
}