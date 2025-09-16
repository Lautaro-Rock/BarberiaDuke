using Dominio;
using Microsoft.Data.SqlClient;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ViewModels;
using ClosedXML.Excel;

namespace BarberiaProyect_Net
{
    public partial class frmMenuIngresos : Form
    {


        public frmMenuIngresos()
        {
            InitializeComponent();
        }

        private void ingresosSemanalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            PagoDTO pagoDTO = new PagoDTO();

            try
            {
                pagoDTO.Fecha = DateTime.Now.Date;
                List<PagoDTO> Listpagos = negocioPago.ListarRecaudacionSemanal(pagoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaFin"].Visible = false;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void frmMenuIngresos_Load(object sender, EventArgs e)
        {

        }

        private void ingresosMensualesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            PagoDTO listPago = new PagoDTO();
            try
            {
                listPago.Fecha = DateTime.Now.Date;
                List<PagoDTO> Listpagos = negocioPago.ListarRecaudadoMensual(listPago);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaFin"].Visible = false;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ingresosAnualesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            PagoDTO listPago = new PagoDTO();
            try
            {
                listPago.Fecha = DateTime.Now.Date;
                List<PagoDTO> Listpagos = negocioPago.ListaRecaudadoAnual(listPago);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaFin"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void seleccionarFechaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            PagoDTO pagoDTO = new PagoDTO();
            NegocioPago ngPago = new NegocioPago();
            try
            {
                frmSelectFechaIngresos newFecha = new frmSelectFechaIngresos();
                if (newFecha.ShowDialog() == DialogResult.OK)
                {
                    pagoDTO.Fecha = newFecha.fechaSelecciona;
                    List<PagoDTO> Listpagos = ngPago.ListaRecaudadoDia(pagoDTO);
                    dgvIngresosList.DataSource = null;
                    dgvIngresosList.DataSource = Listpagos;
                    dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvIngresosList.Columns["FechaFin"].Visible = false;
                }

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void seleccioanarRangoDeFechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PagoDTO pagoDTO = new PagoDTO();
            NegocioPago ngPago = new NegocioPago();
            try
            {
                frmIngresosDesdeHasta newFecha = new frmIngresosDesdeHasta();
                if (newFecha.ShowDialog() == DialogResult.OK)
                {
                    pagoDTO.Fecha = newFecha.fechaDesde;
                    pagoDTO.FechaFin = newFecha.fechaHasta;
                    List<PagoDTO> Listpagos = ngPago.ListaRecaudadoDesdeHasta(pagoDTO);
                    dgvIngresosList.DataSource = null;
                    dgvIngresosList.DataSource = Listpagos;
                    dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvIngresosList.Columns["FechaFin"].Visible = false;
                }

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void corteRegistradosEstaSemanaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClienteDTO clienteDTO = new ClienteDTO();
            NegocioCliente negocioCliente = new NegocioCliente();
            try
            {
                clienteDTO.Fecha = DateTime.Now.Date;
                List<ClienteDTO> lista = negocioCliente.listarClienteSemnales(clienteDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = lista;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void atencionMensualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClienteDTO clienteDTO = new ClienteDTO();
            NegocioCliente negocioCliente = new NegocioCliente();
            try
            {
                clienteDTO.Fecha = DateTime.Now.Date;
                List<ClienteDTO> lista = negocioCliente.listarClienteMensual(clienteDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = lista;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void filtrarPorClienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClienteDTO clienteDTO = new ClienteDTO();
            NegocioCliente negocioCliente = new NegocioCliente();
            try
            {
                SelectFiltroCliente selectFiltroCliente = new SelectFiltroCliente();
                selectFiltroCliente.ShowDialog();
                if (selectFiltroCliente.DialogResult == DialogResult.OK)
                {
                    clienteDTO.Cliente = selectFiltroCliente.nombreSeleccionado;
                    List<ClienteDTO> lista = negocioCliente.filtroCliente(clienteDTO);
                    dgvIngresosList.DataSource = null;
                    dgvIngresosList.DataSource = lista;
                    dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void seleccionarRangoDeFechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EgresoDTO egresoDTO = new EgresoDTO();
            NegocioPago negocioPago = new NegocioPago();
            try
            {
                frmFiltrarDesdeHastaEgreso frmEgresoSince = new frmFiltrarDesdeHastaEgreso();
                if (frmEgresoSince.ShowDialog() == DialogResult.OK)
                {
                    egresoDTO.FechaTurno = frmEgresoSince.fechaDesde;
                    egresoDTO.FechaTurnoDos = frmEgresoSince.fechaHasta;
                    List<EgresoDTO> lista = negocioPago.FiltrarEgresoDesdeHasta(egresoDTO);
                    dgvIngresosList.DataSource = null;
                    dgvIngresosList.DataSource = lista;
                    dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvIngresosList.Columns["FechaTurnoDos"].Visible = false;

                }
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ExportarExcel(DataGridView dgv, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Ingresos");

                // Encabezados
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                    ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                }

                // Filas
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (!dgv.Rows[i].IsNewRow)
                    {
                        for (int j = 0; j < dgv.Columns.Count; j++)
                        {
                            ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value?.ToString();
                        }
                    }
                }

                ws.Columns().AdjustToContents(); // Ajustar ancho
                wb.SaveAs(path);
            }
        }


        private void generarExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            sfd.FileName = "ReporteIngresos.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcel(dgvIngresosList, sfd.FileName);
                MessageBox.Show("Excel generado correctamente.");
            }
        }

        private void insumosSemanalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            EgresoDTO egresoDTO = new EgresoDTO();

            try
            {
                egresoDTO.FechaTurno = DateTime.Now.Date;
                List<EgresoDTO> Listpagos = negocioPago.EgresoSemanal(egresoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaTurnoDos"].Visible = false;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void agresosMensualesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            EgresoDTO egresoDTO = new EgresoDTO();

            try
            {
                egresoDTO.FechaTurno = DateTime.Now.Date;
                List<EgresoDTO> Listpagos = negocioPago.EgresoMensual(egresoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaTurnoDos"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void egresosAnualesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            EgresoDTO egresoDTO = new EgresoDTO();

            try
            {
                egresoDTO.FechaTurno = DateTime.Now.Date;
                List<EgresoDTO> Listpagos = negocioPago.EgresoAnual(egresoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["FechaTurnoDos"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void seleccionarFechaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EgresoDTO egresoDTO = new EgresoDTO();
            NegocioPago negocioPago = new NegocioPago();
            try
            {
                frmFiltriarDiaEgreso egresoDay = new frmFiltriarDiaEgreso();
                if (egresoDay.ShowDialog() == DialogResult.OK)
                {
                    egresoDTO.FechaTurno = egresoDay.fechaElegida;
                    List<EgresoDTO> Listpagos = negocioPago.FiltrarDiaEgreso(egresoDTO);
                    dgvIngresosList.DataSource = null;
                    dgvIngresosList.DataSource = Listpagos;
                    dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvIngresosList.Columns["FechaTurnoDos"].Visible = false;
                }
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ingresoSemanalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            MetodoDTO metodoDTO = new MetodoDTO();
            try
            {
                metodoDTO.Fecha = DateTime.Now.Date;
                List<MetodoDTO> Listpagos = negocioPago.MetodoSemanal(metodoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["Fecha"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ingresoMensualToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            MetodoDTO metodoDTO = new MetodoDTO();
            try
            {
                metodoDTO.Fecha = DateTime.Now.Date;
                List<MetodoDTO> Listpagos = negocioPago.MetodoMensual(metodoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["Fecha"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ingresoSemanalToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            BarberoDTO barberoDTO = new BarberoDTO();
            try
            {
                barberoDTO.Fecha = DateTime.Now.Date;
                List<BarberoDTO> Listpagos = negocioPago.BarberoSemanalIngreso(barberoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["Fecha"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ingresoMensualToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            NegocioPago negocioPago = new NegocioPago();
            BarberoDTO barberoDTO = new BarberoDTO();
            try
            {
                barberoDTO.Fecha = DateTime.Now.Date;
                List<BarberoDTO> Listpagos = negocioPago.BarberoMensualIngreso(barberoDTO);
                dgvIngresosList.DataSource = null;
                dgvIngresosList.DataSource = Listpagos;
                dgvIngresosList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvIngresosList.Columns["Fecha"].Visible = false;
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
