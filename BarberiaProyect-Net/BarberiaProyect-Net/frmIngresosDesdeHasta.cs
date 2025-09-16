using Microsoft.Data.SqlClient;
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
    public partial class frmIngresosDesdeHasta : Form
    {
        public DateTime fechaDesde { get; set; }
        public DateTime fechaHasta { get; set; }
        public frmIngresosDesdeHasta()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                fechaDesde = FechaUno.Value.Date;
                fechaHasta = FechaDos.Value.Date;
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
