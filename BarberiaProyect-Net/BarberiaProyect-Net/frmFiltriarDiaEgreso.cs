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
    public partial class frmFiltriarDiaEgreso : Form
    {
        public DateTime fechaElegida { get; set; }
        public frmFiltriarDiaEgreso()
        {
            InitializeComponent();
        }

        private void frmFiltriarDiaEgreso_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            fechaElegida = TimeValue.Value.Date;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
