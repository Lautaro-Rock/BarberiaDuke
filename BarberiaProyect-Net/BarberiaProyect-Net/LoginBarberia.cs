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
    public partial class LoginBarberia : Form
    {
        public LoginBarberia()
        {
            InitializeComponent();
        }

        private void LoginBarberia_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NegocioBarbero negocioBarbero = new NegocioBarbero();
            Barbero barbero = new Barbero();
            try
            {
                barbero.Email = txtEmail.Text;
                barbero.Password = textPass.Text;
               bool estado=negocioBarbero.Login(barbero);
                if (estado)
                {
                    MessageBox.Show("Bievenido al sistema "+barbero.Email, "Inicio de sesion exitoso...");
                    frmMenuBarberia menu = new frmMenuBarberia();
                    menu.ShowDialog();
                }
                else
                {
                  MessageBox.Show("Usuario o Contraseña Incorrecta","Inicio de sesion fallido...");
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
