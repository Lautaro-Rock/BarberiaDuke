using ClosedXML;
using ClosedXML.Excel;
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

namespace BarberiaProyect_Net
{
    public partial class frmMenuTurno : Form
    {
        int turnoSeleccionado = -1;
        public frmMenuTurno()
        {
            InitializeComponent();
        }

        private void frmMenuTurno_Load(object sender, EventArgs e)
        {
            Listar();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmNewTurno frmNewTurno = new frmNewTurno();
            frmNewTurno.Show();
        }

        private void Listar()
        {
            try
            {
                NegocioTurno negocioTurno = new NegocioTurno();
                List<Turno> lista = negocioTurno.ListarTurnos();
                dgvTurnos.DataSource = null;
                dgvTurnos.DataSource = lista;
                dgvTurnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvTurnos.Columns["IdBarbero"].Visible = false;
                dgvTurnos.Columns["IdTipoCorte"].Visible = false;
                dgvTurnos.Columns["Servicio"].Visible = false;
                dgvTurnos.Columns["idCliente"].Visible = false;

                dgvTurnos.Columns["idTurno"].HeaderText = "N_Corte";
                dgvTurnos.Columns["NombreBarbero"].HeaderText = "Barbero";
                dgvTurnos.Columns["NombreCliente"].HeaderText = "Cliente";
                dgvTurnos.Columns["PrecioFinal"].HeaderText = "Precio";

                dgvTurnos.Columns["idTurno"].DisplayIndex = 0;
                dgvTurnos.Columns["NombreBarbero"].DisplayIndex = 1;
                dgvTurnos.Columns["NombreCliente"].DisplayIndex = 2;
                dgvTurnos.Columns["PrecioFinal"].DisplayIndex = 3;
                dgvTurnos.Columns["Fecha"].DisplayIndex = 4;
                dgvTurnos.Columns["Estado"].DisplayIndex = 5;


                if (dgvTurnos.Rows.Count > 0)
                    dgvTurnos.Rows[0].Selected = true;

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

        private void button1_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void SeleccionarTurno()
        {
            if (dgvTurnos.CurrentRow != null)
            {
                if (dgvTurnos.CurrentRow.DataBoundItem is Turno Turno)
                {
                    turnoSeleccionado = Turno.idTurno;
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un turno");
                    turnoSeleccionado = -1;

                }
            }
        }

        private void dgvTurnos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarTurno();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            NegocioTurno negocioTurno = new NegocioTurno();
            NegocioPago ngPago = new NegocioPago();
            Turno turno = new Turno();
            Pago pago = new Pago();
            try
            {
                if (turnoSeleccionado == -1)
                {
                    MessageBox.Show("Debe seleccionar un turno");
                    return;
                }
                else
                {
                    DialogResult result = MessageBox.Show("¿Está seguro que desea cerrar el turno seleccionado?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.No)
                    {
                        return;
                    }
                    else if (result == DialogResult.Yes)
                    {
                        frmSeleccionarPago SelectPago = new frmSeleccionarPago();
                        if (SelectPago.ShowDialog() == DialogResult.OK)
                        {
                            string metodoPago = SelectPago.PagoSeleccionado;

                            Turno pagObjet = (Turno)dgvTurnos.CurrentRow.DataBoundItem;
                            pago.idTurno = turnoSeleccionado;
                            pago.Fecha = pagObjet.Fecha;
                            pago.MetodoPago = metodoPago;
                            ngPago.NuevoPago(pago);
                            turno.idTurno = turnoSeleccionado;
                            negocioTurno.EliminarTurno(turno);
                            MessageBox.Show("Exito al cerrar el turno", "Cerrando turno en el sistema");
                            Listar();
                        }
                    }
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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (turnoSeleccionado == -1)
                {
                    MessageBox.Show("Debe seleccionar un turno", "Error en el sistema");
                    return;
                }
                else
                {
                    frmEditarTurno frmNewTurno = new frmEditarTurno(turnoSeleccionado);
                    frmNewTurno.Show();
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

        private void dgvTurnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ExportarExcelGenerico(DataGridView dgv, string nombreHoja, string path)
        {
            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add(nombreHoja);

                // Encabezados
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                    ws.Cell(1, i + 1).Style.Font.Bold = true;
                    ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightGray;
                    ws.Cell(1, i + 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    ws.Cell(1, i + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // Filas
                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    if (!dgv.Rows[i].IsNewRow)
                    {
                        for (int j = 0; j < dgv.Columns.Count; j++)
                        {
                            ws.Cell(i + 2, j + 1).Value = dgv.Rows[i].Cells[j].Value?.ToString();
                            ws.Cell(i + 2, j + 1).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        }
                    }
                }

                // Ajustar ancho de columnas y activar filtros
                ws.Columns().AdjustToContents();
                ws.RangeUsed().SetAutoFilter();

                wb.SaveAs(path);
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            sfd.FileName = "ReporteTurnos.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcelGenerico(dgvTurnos, "Turnos", sfd.FileName);
                MessageBox.Show("Excel de turnos generado correctamente.");
            }
        }
    }
}
