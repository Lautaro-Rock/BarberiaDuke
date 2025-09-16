using Dominio;
using Microsoft.Data.SqlClient;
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
    public partial class frmNewCliente : Form
    {
        public frmNewCliente()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            NegocioCliente negocioCliente = new NegocioCliente();

            try
            {
                cliente.Nombre = NombreClienteBox.Text;
                cliente.Telefono = TelefonoClienteBox.Text;
                cliente.Registro = DateBox.Value.Date;
                negocioCliente.AgregarCliente(cliente);
                MessageBox.Show("Cliente agregado exitosamente al sistema", "Agregando cliente al sistema");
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

        private void frmNewCliente_Load(object sender, EventArgs e)
        {

        }


    }
}
