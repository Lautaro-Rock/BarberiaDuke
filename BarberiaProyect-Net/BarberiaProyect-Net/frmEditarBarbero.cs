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
using Microsoft.Data.SqlClient;

namespace BarberiaProyect_Net
{
    public partial class frmEditarBarbero : Form
    {
        int idBarberoElegido;
        public frmEditarBarbero(int barberoSeleccionado)
        {
            InitializeComponent();
            this.idBarberoElegido = barberoSeleccionado;
        }

        private void frmEditarBarbero_Load(object sender, EventArgs e)
        {
            idBarbero.Text = idBarberoElegido.ToString();
            StateBox.Items.Add("Activo");
            StateBox.Items.Add("Inactivo");
        }

        bool estadoSelecionado = true;

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioBarbero negocio = new NegocioBarbero();
            Barbero modificado = new Barbero();

            try
            {
                modificado.IdBarbero = idBarberoElegido;
                modificado.Nombre = EditBarberoName.Text;
                modificado.Email = EditBarberoCorreo.Text;
                modificado.Password = EditBarberoPass.Text;
                modificado.Estado = estadoSelecionado;
                negocio.Modificar(modificado);
                MessageBox.Show("Barbero modificado con éxito");
            }
            catch (SqlException sqlError)
            {
                MessageBox.Show(sqlError.Message);
                MessageBox.Show("Error en la base de datos: " + sqlError.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void idBarbero_Click(object sender, EventArgs e)
        {

        }

        private void StateBox_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (StateBox.SelectedItem != null && StateBox.SelectedItem.ToString() == "Activo")
            {
                estadoSelecionado = true;
            }
            else
            {
                estadoSelecionado = false;
            }

        }
    }
}
