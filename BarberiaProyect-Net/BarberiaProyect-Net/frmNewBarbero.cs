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
    public partial class frmNewBarbero : Form
    {
        public frmNewBarbero()
        {
            InitializeComponent();
        }

        private void frmNewBarbero_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioBarbero negocio = new NegocioBarbero();
            Barbero nuevo = new Barbero();
            try
            {
                nuevo.Nombre = RegisterNameBox.Text;
                nuevo.Email = RegisterCorreoBox.Text;
                nuevo.Password = RegisterPassBox.Text;
                nuevo.Estado = true;
                negocio.Agregar(nuevo);
                MessageBox.Show("Barbero agregado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
