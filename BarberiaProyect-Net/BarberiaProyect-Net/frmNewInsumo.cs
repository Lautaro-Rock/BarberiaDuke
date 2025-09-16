using Dominio;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BarberiaProyect_Net
{
    public partial class frmNewInsumo : Form
    {
        public frmNewInsumo()
        {
            InitializeComponent();
        }

        private void frmNewInsumo_Load(object sender, EventArgs e)
        {

        }

        private void NewInsumo_Click(object sender, EventArgs e)
        {
            NegocioInsumo negocioInsumo = new NegocioInsumo();
            Insumo insumo = new Insumo();
            try
            {
                insumo.Nombre = NameBoxInsumo.Text;
                insumo.Marca = MarcaBoxInsumo.Text;
                insumo.Stock = int.Parse(StockBoxInsumo.Text);
                insumo.Precio = decimal.Parse(PrecioBoxInsumo.Text);
                insumo.FechaIngreso = FechaBoxInsumo.Value.Date;
                negocioInsumo.NuevoInsumo(insumo);
                MessageBox.Show("Insumo agregado exitosamente al sistema", "Agregando insumo al sistema");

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
    }
}
