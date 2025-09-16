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
    public partial class frmFiltrarDesdeHastaEgreso : Form
    {
        public DateTime fechaDesde { get; set; }
        public DateTime fechaHasta { get; set; }

        public frmFiltrarDesdeHastaEgreso()
        {
            InitializeComponent();
        }

        private void frmFiltrarDesdeHastaEgreso_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            fechaHasta = TimeDesde.Value.Date;
            fechaDesde = TimeHasta.Value.Date;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
