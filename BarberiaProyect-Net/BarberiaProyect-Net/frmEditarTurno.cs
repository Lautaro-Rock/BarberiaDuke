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
    public partial class frmEditarTurno : Form
    {
        int idSeleccionado;
        public frmEditarTurno(int idSeleccionado)
        {
            InitializeComponent();
            this.idSeleccionado = idSeleccionado;
        }

        private void frmEditarTurno_Load(object sender, EventArgs e)
        {
            NegocioBarbero negocioBarbero = new NegocioBarbero();
            NegocioCliente negocioCliente = new NegocioCliente();
            NegocioServicio negocioServicio = new NegocioServicio();
            try
            {
                idElegido.Text=idSeleccionado.ToString();

                EditBarbero.DataSource = negocioBarbero.Listar();
                EditBarbero.DisplayMember = "Nombre";
                EditBarbero.ValueMember = "IdBarbero";

                editCliente.DataSource = negocioCliente.ListarClientes();
                editCliente.DisplayMember = "Nombre";
                editCliente.ValueMember = "N_Cliente";


                EditTipoCorte.DataSource = negocioServicio.ListarServicios();
                EditTipoCorte.DisplayMember = "Nombre";
                EditTipoCorte.ValueMember = "N_Servicio";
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
            NegocioTurno editarTurno = new NegocioTurno();
            Turno turno = new Turno();
            try
            {
                turno.idTurno = idSeleccionado;
                turno.IdBarbero = Convert.ToInt32(EditBarbero.SelectedValue);
                turno.idCliente = Convert.ToInt32(editCliente.SelectedValue);
                turno.IdTipoCorte = Convert.ToInt32(EditTipoCorte.SelectedValue);
                Servicio PrecioFinal = EditTipoCorte.SelectedItem != null ? (Servicio)EditTipoCorte.SelectedItem : new Servicio { Precio = 0 };
                turno.PrecioFinal = Convert.ToInt32(PrecioFinal.Precio);
                turno.Estado = true;
                turno.Fecha = dateTimeFecha.Value;
                editarTurno.EditarTurno(turno);
                MessageBox.Show("Turno actualizado correctamente", "Turno editado en el sistema");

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
