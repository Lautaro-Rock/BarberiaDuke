using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace BarberiaProyect_Net
{
    public partial class frmMenuInsumos : Form
    {
        int InsumoSeleccionado = -1;

        public frmMenuInsumos()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (InsumoSeleccionado == -1)
            {
                MessageBox.Show("Debe seleccionar un insumo.");
            }
            {
                frmEditarInsumo frmEditarInsumo = new frmEditarInsumo(InsumoSeleccionado);
                frmEditarInsumo.Show();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmNewInsumo frmNewInsumo = new frmNewInsumo();
            frmNewInsumo.Show();
        }

        private void frmMenuInsumos_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioInsumo negocioInsumo = new NegocioInsumo();
                List<Insumo> lista = negocioInsumo.ListarInsumos();
                dgvInsumos.DataSource = null;
                dgvInsumos.DataSource = lista;
                dgvInsumos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvInsumos.Rows.Count > 0)
                    dgvInsumos.Rows[0].Selected = true;
            }
            catch (SqlException SqlError)
            {
                MessageBox.Show("Error en la base de datos: " + SqlError.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                NegocioInsumo negocioInsumo = new NegocioInsumo();
                List<Insumo> lista = negocioInsumo.ListarInsumos();
                dgvInsumos.DataSource = null;
                dgvInsumos.DataSource = lista;
                dgvInsumos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvInsumos.Rows.Count > 0)
                    dgvInsumos.Rows[0].Selected = true;
            }
            catch (SqlException SqlError)
            {
                MessageBox.Show("Error en la base de datos: " + SqlError.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvInsumos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarInsumo();
        }

        public void SeleccionarInsumo()
        {
            if (dgvInsumos.CurrentRow != null)
            {
                if (dgvInsumos.CurrentRow.DataBoundItem is Insumo insumo)
                {
                    InsumoSeleccionado = insumo.Identificador;
                }
                else
                {
                    MessageBox.Show("Error al seleccionar el insumo.");
                    InsumoSeleccionado = -1;
                }

            }
        }

        private void dgvInsumos_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
            sfd.FileName = "ReporteInsumos.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcelGenerico(dgvInsumos, "Insumos", sfd.FileName);
                MessageBox.Show("Excel de insumos generado correctamente.");
            }
        }
    }
}
