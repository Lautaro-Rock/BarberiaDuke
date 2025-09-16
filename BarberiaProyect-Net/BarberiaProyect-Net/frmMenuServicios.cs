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
    public partial class frmMenuServicios : Form
    {
        int idServicio;
        public frmMenuServicios()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmNewServicio frmAgregar = new frmNewServicio();
            frmAgregar.Show();
        }

        private void frmMenuServicios_Load(object sender, EventArgs e)
        {

            Lista();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lista();
        }

        private void idSeleccionado()
        {
            if (dgvDatoServicios.CurrentRow != null)
            {
                if (dgvDatoServicios.CurrentRow.DataBoundItem is Servicio servicio)
                {
                    idServicio = servicio.N_Servicio;
                }
                else
                {
                    MessageBox.Show("No se pudo obtener el servicio seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    idServicio = -1;
                }
            }
        }

        private void dgvDatoServicios_SelectionChanged(object sender, EventArgs e)
        {
            idSeleccionado();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (idServicio != -1)
            {
                frmEditarServicio frmEditar = new frmEditarServicio(idServicio);
                frmEditar.Show();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un servicio primero", "Error al seleccionar un servicio");
                return;
            }
        }

        public void Lista()
        {
            try
            {
                NegocioServicio negocioServicio = new NegocioServicio();
                List<Servicio> listaServicios = negocioServicio.ListarServicios();
                dgvDatoServicios.DataSource = null;
                dgvDatoServicios.DataSource = listaServicios;
                dgvDatoServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvDatoServicios.Rows.Count > 0)
                    dgvDatoServicios.Rows[0].Selected = true;

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error en la base de datos: " + errorSql.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            NegocioServicio negocioServicio = new NegocioServicio();
            Servicio servicio = new Servicio();
            try
            {
                DialogResult result = MessageBox.Show("¿Está seguro que desea dar de baja el servicio seleccionado?", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }
                else
                {
                    servicio.N_Servicio = idServicio;
                    negocioServicio.EliminarServicio(servicio);
                    MessageBox.Show("Servicio dado de baja correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Lista();
                }

            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error en la base de datos: " + errorSql.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void button4_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            sfd.FileName = "ReporteTurnos.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcelGenerico(dgvDatoServicios, "Turnos", sfd.FileName);
                MessageBox.Show("Excel de turnos generado correctamente.");
            }
        }
    }
}
