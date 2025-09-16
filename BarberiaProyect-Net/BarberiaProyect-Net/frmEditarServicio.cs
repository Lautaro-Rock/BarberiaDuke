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
    public partial class frmEditarServicio : Form
    {
        int selectId;

        public frmEditarServicio(int IdSeleccionado)
        {
            InitializeComponent();
            selectId = IdSeleccionado;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioServicio ngServicio = new NegocioServicio();
            Servicio servicio = new Servicio();
            try
            {
                servicio.N_Servicio = selectId;
                servicio.Nombre = NombreServicio.Text;
                servicio.Precio = decimal.Parse(NumericService.Text);
                ngServicio.EditarNegocio(servicio);
                MessageBox.Show("Servicio editado exitosamente", "Edición exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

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
        private void frmEditarServicio_Load(object sender, EventArgs e)
        {
            IdSeleccionado.Text = selectId.ToString();
        }

        private void IdSeleccionado_Click(object sender, EventArgs e)
        {

        }
    }
}
