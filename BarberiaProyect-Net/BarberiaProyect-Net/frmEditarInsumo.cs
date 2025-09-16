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

namespace BarberiaProyect_Net
{
    public partial class frmEditarInsumo : Form
    {
        int insumoSeleccionado;
        public frmEditarInsumo(int id)
        {
            InitializeComponent();
            insumoSeleccionado = id;
        }

        private void frmEditarInsumo_Load(object sender, EventArgs e)
        {
            idSelect.Text = insumoSeleccionado.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioInsumo negocioInsumo = new NegocioInsumo();
            Insumo insumo = new Insumo();
            try
            {
                insumo.Identificador = insumoSeleccionado;
                insumo.Nombre = EditInsumoNombre.Text;
                insumo.Marca = EditInsumoMarca.Text;
                insumo.Stock = int.Parse(EditInsumoStock.Text);
                insumo.FechaIngreso = EditInsumoFecha.Value.Date;
                insumo.Precio = decimal.Parse(EditInsumoPrecio.Text);
                negocioInsumo.EditarInsumo(insumo);
                MessageBox.Show("Insumo editado con éxito", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException)
            {

                MessageBox.Show("Error en la base de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void idSelect_Click(object sender, EventArgs e)
        {

        }
    }
}
