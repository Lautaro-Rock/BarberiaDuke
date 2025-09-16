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
using ClosedXML.Excel;

namespace BarberiaProyect_Net
{
    public partial class frmMenuClientes : Form
    {

        int idClienteSelect = -1;
        public frmMenuClientes()
        {
            InitializeComponent();
        }

        private void frmMenuClientes_Load(object sender, EventArgs e)
        {
            NegocioCliente negocioCliente = new NegocioCliente();
            List<Cliente> listaClientes = negocioCliente.ListarClientes();
            try
            {
                dgvDatosClientes.DataSource = null;
                dgvDatosClientes.DataSource = listaClientes;
                dgvDatosClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (dgvDatosClientes.Rows.Count > 0)
                    dgvDatosClientes.Rows[0].Selected = true;
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show("Error en la base de datos: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmNewCliente newClienteForm = new frmNewCliente();
            newClienteForm.ShowDialog();
        }

        private void dgvDatosClientes_SelectionChanged(object sender, EventArgs e)
        {
            SeleccionarCliente();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Listar();
        }

        private void EditButtonCliente_Click(object sender, EventArgs e)
        {
            if (idClienteSelect != -1)
            {
                frmEditCliente editClienteForm = new frmEditCliente(idClienteSelect);
                editClienteForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Debe seleccionar un cliente primero.");
            }
        }


        private void SeleccionarCliente()
        {
            if (dgvDatosClientes.CurrentRow != null)
            {
                if (dgvDatosClientes.CurrentRow.DataBoundItem is Cliente Cliente)
                {
                    idClienteSelect = Cliente.N_Cliente;
                }
                else
                {
                    MessageBox.Show("No hay fila seleccionada.");
                    idClienteSelect = -1;
                }

            }

        }

        private void dgvDatosClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            NegocioCliente negocioCliente = new NegocioCliente();
            Cliente cliente = new Cliente();
            try
            {
                cliente.N_Cliente = idClienteSelect;
                DialogResult result = MessageBox.Show("¿Está seguro que desea dar de baja el cliente seleccionado?", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                {
                    return;
                }
                else if (result == DialogResult.Yes)
                {
                    negocioCliente.EliminarCliente(cliente);
                    MessageBox.Show("Exito al dar de baja el cliente", "Dando de baja cliente del sistema");
                    Listar();
                }
            }
            catch (SqlException sqlEx)
            {
                // Errores específicos de SQL
                MessageBox.Show("Error en la base de datos: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Otros errores generales
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ExportarExcelClientes(DataGridView dgv, string path)
        {
        using (var wb = new XLWorkbook())
        {
            var ws = wb.Worksheets.Add("Clientes");

            // Encabezados
            for (int i = 0; i < dgv.Columns.Count; i++)
            {
                ws.Cell(1, i + 1).Value = dgv.Columns[i].HeaderText;
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.LightBlue;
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

        public void Listar() {

            NegocioCliente negocioCliente = new NegocioCliente();
            List<Cliente> listaClientes = negocioCliente.ListarClientes();
            try
            {
                dgvDatosClientes.DataSource = null;
                dgvDatosClientes.DataSource = listaClientes;
                dgvDatosClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


            }
            catch (SqlException sqlEx)
            {
                // Errores específicos de SQL
                MessageBox.Show("Error en la base de datos: " + sqlEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                // Otros errores generales
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }



    private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            sfd.FileName = "ReporteClientes.xlsx";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportarExcelClientes(dgvDatosClientes, sfd.FileName);
                MessageBox.Show("Excel de clientes generado correctamente.");
            }
        }
    }
}
