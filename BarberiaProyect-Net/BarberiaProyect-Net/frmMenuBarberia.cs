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
    public partial class frmMenuBarberia : Form
    {
        public frmMenuBarberia()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmMenuClientes frmMenuClientes = new frmMenuClientes();
            frmMenuClientes.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MenuBarberosDisp frmMenuBarberosDisponibles = new MenuBarberosDisp();
            frmMenuBarberosDisponibles.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmMenuInsumos frmMenuInsumos = new frmMenuInsumos();
            frmMenuInsumos.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmMenuServicios frmMenuServicios = new frmMenuServicios();
            frmMenuServicios.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmMenuTurno frmMenuTurno = new frmMenuTurno();
            frmMenuTurno.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmMenuIngresos ingresos= new frmMenuIngresos();
            ingresos.Show();
        }
    }
}
