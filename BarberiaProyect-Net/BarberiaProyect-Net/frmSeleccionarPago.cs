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
    public partial class frmSeleccionarPago : Form
    {
        public string PagoSeleccionado { get; private set; }

        public frmSeleccionarPago()
        {
            InitializeComponent();
        }

        private void SelectMetodo_Click(object sender, EventArgs e)
        {
            if (RadioEfectivo.Checked)
                PagoSeleccionado = "Efectivo";
            else if (MercadoRadio.Checked)
                PagoSeleccionado = "Mercado Pago";
            else if (OtroRadio.Checked)
                PagoSeleccionado = "Otro";
            else
            {
                MessageBox.Show("Debe seleccionar un tipo de pago");
                return;
            }

            this.DialogResult = DialogResult.OK; 
            this.Close(); 
        }
    }
}
