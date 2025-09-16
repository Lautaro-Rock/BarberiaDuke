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
    public partial class frmNewTurno : Form
    {
        public frmNewTurno()
        {
            InitializeComponent();
        }

        private void frmNewTurno_Load(object sender, EventArgs e)
        {
            NegocioBarbero negocioBarbero = new NegocioBarbero();
            NegocioServicio negocioServicio = new NegocioServicio();
            NegocioCliente negocioCliente = new NegocioCliente();

            try
            {
                SelectBarberoBox.DataSource = negocioBarbero.Listar();
                SelectBarberoBox.DisplayMember = "Nombre";
                SelectBarberoBox.ValueMember = "IdBarbero";

                SelectServicioBox.DataSource = negocioServicio.ListarServicios();
                SelectServicioBox.DisplayMember = "Nombre";
                SelectServicioBox.ValueMember = "N_Servicio";

                SelectClienteBox.DataSource = negocioCliente.ListarClientes();
                SelectClienteBox.DisplayMember = "Nombre";
                SelectClienteBox.ValueMember = "N_Cliente";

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

        private void SelectBarberoBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            NegocioTurno negocioTurno = new NegocioTurno();
            Turno nuevoTurno = new Turno();

            try
            {
                nuevoTurno.IdBarbero = Convert.ToInt32(SelectBarberoBox.SelectedValue);
                nuevoTurno.idCliente = Convert.ToInt32(SelectClienteBox.SelectedValue);
                nuevoTurno.IdTipoCorte = Convert.ToInt32(SelectServicioBox.SelectedValue);

                Servicio PrecioObtenido = SelectServicioBox.SelectedItem != null ? (Servicio)SelectServicioBox.SelectedItem : new Servicio { Precio = 0 };

                nuevoTurno.PrecioFinal = PrecioObtenido.Precio;

                nuevoTurno.Fecha = SelectFechaTime.Value;

                nuevoTurno.Estado=true;

                negocioTurno.nuevoTurno(nuevoTurno);

                MessageBox.Show("Turno creado correctamente.");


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

