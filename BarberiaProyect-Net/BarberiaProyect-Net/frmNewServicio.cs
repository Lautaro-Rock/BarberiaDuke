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
using Negocio;
using Dominio;

namespace BarberiaProyect_Net
{
    public partial class frmNewServicio : Form
    {
        public frmNewServicio()
        {
            InitializeComponent();
        }

        private void AgregarServicioNew_Click(object sender, EventArgs e)
        {
            NegocioServicio negocioServicio = new NegocioServicio();
            Servicio nuevoServicio = new Servicio();

            try
            {
                nuevoServicio.Nombre = ServicioBoxNombre.Text;
                nuevoServicio.Precio = decimal.Parse(ServicioPrecioBox.Text);
                negocioServicio.nuevoServicio(nuevoServicio);
                MessageBox.Show("Servicio agregado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException sqlError)
            {
                MessageBox.Show("Error en la base de datos: " + sqlError.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Se produjo un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
