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
using ClosedXML;

namespace BarberiaProyect_Net
{
    public partial class MenuBarberosDisp : Form
    {
        int barberoSeleccionado = -1;

        public MenuBarberosDisp()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmNewBarbero frmNewBarbero = new frmNewBarbero();
            frmNewBarbero.Show();
        }

        private void MenuBarberosDisp_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioBarbero negocio = new NegocioBarbero();
                List<Barbero> lista = negocio.Listar();
                dgvDateBarberos.DataSource = null;
                dgvDateBarberos.DataSource = lista;
                dgvDateBarberos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDateBarberos.Columns["Password"].HeaderText = "Clave";
                dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
                dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
                if (dgvDateBarberos.Rows.Count > 0)
                    dgvDateBarberos.Rows[0].Selected = true;

            }
            catch (SqlException erroSql)
            {

                MessageBox.Show("Error en la base de datos: " + erroSql.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDateBarberos_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarBarbero();
        }

        public void SeleccionarBarbero()
        {
            if (dgvDateBarberos.CurrentRow != null)
            {
                if (dgvDateBarberos.CurrentRow.DataBoundItem is Barbero Barbero)
                {
                    barberoSeleccionado = Barbero.IdBarbero;
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un barbero primero.");
                    barberoSeleccionado = -1;
                }
            }
        }

        private void FalseUser_Click(object sender, EventArgs e)
        {
            NegocioBarbero negocio = new NegocioBarbero();
            Barbero inabilitar = new Barbero();
            try
            {
                if (barberoSeleccionado == -1)
                {
                    MessageBox.Show("Debe seleccionar un barbero primero.");
                    return;
                }
                else
                {
                    inabilitar.IdBarbero = barberoSeleccionado;
                    inabilitar.Estado = false;
                    negocio.InabilitarBarbero(inabilitar);
                    MessageBox.Show("Barbero inhabilitado con éxito");
                    Listar();

                }
            }
            catch (SqlException ex)
            {

                MessageBox.Show("Error en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                NegocioBarbero negocio = new NegocioBarbero();
                List<Barbero> lista = negocio.Listar();
                dgvDateBarberos.DataSource = null;
                dgvDateBarberos.DataSource = lista;
                dgvDateBarberos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvDateBarberos.Columns["Password"].HeaderText = "Clave";
                dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
                dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
                if (dgvDateBarberos.Rows.Count > 0)
                    dgvDateBarberos.Rows[0].Selected = true;

            }
            catch (SqlException erroSql)
            {

                MessageBox.Show("Error en la base de datos: " + erroSql.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (barberoSeleccionado == -1)
                {
                    MessageBox.Show("Debe seleccionar un barbero primero.");
                    return;
                }
                else
                {
                    frmEditarBarbero editarBarbero = new frmEditarBarbero(barberoSeleccionado);
                    editarBarbero.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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


        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            sfd.FileName = "ReporteTurnos.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcelGenerico(dgvDateBarberos, "Turnos", sfd.FileName);
                MessageBox.Show("Excel de turnos generado correctamente.");
            }
        }

        public void Listar()
        {
            NegocioBarbero negocio = new NegocioBarbero();
            List<Barbero> lista = negocio.Listar();
            dgvDateBarberos.DataSource = null;
            dgvDateBarberos.DataSource = lista;
            dgvDateBarberos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDateBarberos.Columns["Password"].HeaderText = "Clave";
            dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
            dgvDateBarberos.Columns["IdBarbero"].HeaderText = "Identificador";
            if (dgvDateBarberos.Rows.Count > 0)
                dgvDateBarberos.Rows[0].Selected = true;
        }
    }
}
