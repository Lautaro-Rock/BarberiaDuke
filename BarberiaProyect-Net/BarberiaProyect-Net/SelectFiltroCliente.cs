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
using ViewModels;

namespace BarberiaProyect_Net
{
    public partial class SelectFiltroCliente : Form
    {
        public string nombreSeleccionado {  get;  set; }

        public SelectFiltroCliente()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SelectFiltroCliente_Load(object sender, EventArgs e)
        {
            try
            {
                NegocioCliente cliente = new NegocioCliente();
                List<Cliente> lista = cliente.ListarClientes();
                comboClietes.DataSource = lista;
                comboClietes.DisplayMember = "Nombre";
                comboClietes.ValueMember = "Nombre";
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                nombreSeleccionado = comboClietes.SelectedValue?.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException errorSql)
            {
                MessageBox.Show("Error de SQL: " + errorSql.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
