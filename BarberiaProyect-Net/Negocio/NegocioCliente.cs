using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;

namespace Negocio
{
    public class NegocioCliente
    {
        public void AgregarCliente(Cliente Cliente)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearProcedimiento("sp_NuevoClienteDuke");
                datos.SetearParametro("@NombreCliente", Cliente.Nombre);
                datos.SetearParametro("@Telefono", Cliente.Telefono);
                datos.SetearParametro("@FechaRegistro", Cliente.Registro);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public List<Cliente> ListarClientes()
        {
            List<Cliente> lista = new List<Cliente>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("FiltrarClientesOrdenado");
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    Cliente aux = new Cliente();
                    aux.N_Cliente = (int)datos.Lector["N_Cliente"];
                    aux.Nombre = (string)datos.Lector["Cliente"];
                    aux.Telefono = (string)datos.Lector["Telefono"];
                    aux.Registro = (DateTime)datos.Lector["Registro"];
                    lista.Add(aux);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.CerrarConexion();
            }
        }

        public void EditarCliente(Cliente Cliente)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearProcedimiento("sp_EditarClienteDuke");
                datos.SetearParametro("@N_Cliente", Cliente.N_Cliente);
                datos.SetearParametro("@NombreCliente", string.IsNullOrWhiteSpace(Cliente.Nombre)?(object)DBNull.Value:Cliente.Nombre);
                datos.SetearParametro("@Telefono", string.IsNullOrWhiteSpace(Cliente.Telefono)?(object)DBNull.Value:Cliente.Telefono);
                datos.SetearParametro("@FechaRegistro", Cliente.Registro);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EliminarCliente(Cliente cliente)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_EliminarClienteDuke");
                datos.SetearParametro("@N_Cliente", cliente.N_Cliente);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }   

        public List<ClienteDTO> listarClienteSemnales(ClienteDTO Cliente)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            List<ClienteDTO>lista= new List<ClienteDTO>();
            try
            {
                accesoDatos.SetearProcedimiento("sp_IngresoClienteSemanal");
                accesoDatos.SetearParametro("@FechaReferenciaSemana",Cliente.Fecha);
                accesoDatos.EjecutarLectura();
                while (accesoDatos.Lector.Read())
                {
                    ClienteDTO cliente = new ClienteDTO();
                    cliente.N_Corte = (int)accesoDatos.Lector["N_Turno"];
                    cliente.Cliente = (string)accesoDatos.Lector["Cliente"];
                    cliente.Fecha = (DateTime)accesoDatos.Lector["FechaTurno"];

                    lista.Add(cliente);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<ClienteDTO> listarClienteMensual(ClienteDTO Cliente)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            List<ClienteDTO> lista = new List<ClienteDTO>();
            try
            {
                accesoDatos.SetearProcedimiento("sp_ReporteMensualClientes");
                accesoDatos.SetearParametro("@FechaReferenciaSemana", Cliente.Fecha);
                accesoDatos.EjecutarLectura();
                while (accesoDatos.Lector.Read())
                {
                    ClienteDTO cliente = new ClienteDTO();
                    cliente.N_Corte = (int)accesoDatos.Lector["N_Turno"];
                    cliente.Cliente = (string)accesoDatos.Lector["Cliente"];
                    cliente.Fecha = (DateTime)accesoDatos.Lector["FechaTurno"];

                    lista.Add(cliente);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<ClienteDTO> filtroCliente(ClienteDTO Cliente)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            List<ClienteDTO> lista = new List<ClienteDTO>();
            try
            {
                accesoDatos.SetearProcedimiento("sp_ReporteClienteFiltro");
                accesoDatos.SetearParametro("@ClienteFiltrado", Cliente.Cliente);
                accesoDatos.EjecutarLectura();
                while (accesoDatos.Lector.Read())
                {
                    ClienteDTO cliente = new ClienteDTO();
                    cliente.N_Corte = (int)accesoDatos.Lector["N_Turno"];
                    cliente.Cliente = (string)accesoDatos.Lector["Cliente"];
                    cliente.Fecha = (DateTime)accesoDatos.Lector["FechaTurno"];

                    lista.Add(cliente);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
