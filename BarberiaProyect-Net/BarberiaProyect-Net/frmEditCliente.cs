using Dominio;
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
    public partial class frmEditCliente : Form
    {
        int idCliente;
        public frmEditCliente(int idCliente)
        {
            InitializeComponent();
            this.idCliente = idCliente;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cliente cliente = new Cliente();
            NegocioCliente negocioCliente = new NegocioCliente();
            try
            {
                cliente.N_Cliente = idCliente;
                cliente.Nombre = EditNameBox.Text;
                cliente.Telefono = EditCelBox.Text;
                cliente.Registro = EditTimeBox.Value.Date;
                negocioCliente.EditarCliente(cliente);
                MessageBox.Show("Exito al editar un cliente", "Editando cliente en el sistema");
            }
            catch (Exception)
            {
                MessageBox.Show("Error al editar un cliente", "Error en el sistema");
                throw;
            }
        }

        private void frmEditCliente_Load(object sender, EventArgs e)
        {
            label3.Text = idCliente.ToString();
        }
    }
}
