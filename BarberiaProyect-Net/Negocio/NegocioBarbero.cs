using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioBarbero
    {
        public bool Login(Barbero barbero)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_LogearUsuario");
                datos.SetearParametro("@Email", barbero.Email);
                datos.SetearParametro("@Password", barbero.Password);
                datos.EjecutarLectura();

               return datos.Lector.Read(); 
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

        public void Agregar(Barbero nuevo)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_NuevoBarbero");
                datos.SetearParametro("@Nombre", nuevo.Nombre);
                datos.SetearParametro("@Email", nuevo.Email);
                datos.SetearParametro("@Password", nuevo.Password);
                datos.SetearParametro("Estado", nuevo.Estado);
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

        public List<Barbero> Listar()
        {
            List<Barbero> lista = new List<Barbero>();
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearConsulta("SELECT * FROM Vw_ListarBarberos;");
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    Barbero aux = new Barbero();
                    aux.IdBarbero = (int)datos.Lector["IdBarbero"];
                    aux.Nombre = (string)datos.Lector["Nombre"];
                    aux.Email = (string)datos.Lector["Email"];
                    aux.Password = (string)datos.Lector["Password"];
                    aux.Estado = (bool)datos.Lector["Activo"];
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

        public void InabilitarBarbero(Barbero modificado)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_InabilitarBarbero");
                datos.SetearParametro("@IdBarbero", modificado.IdBarbero);
                datos.SetearParametro("@Estado", modificado.Estado);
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

        public void Modificar(Barbero modificado)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_EditarBarbero");
                datos.SetearParametro("@IdBarbero ", modificado.IdBarbero);
                datos.SetearParametro("@Nombre", string.IsNullOrWhiteSpace(modificado.Nombre)?(object)DBNull.Value : modificado.Nombre);
                datos.SetearParametro("@Correo", string.IsNullOrWhiteSpace(modificado.Email)?(object)DBNull.Value:modificado.Email);
                datos.SetearParametro("@Password", string.IsNullOrWhiteSpace(modificado.Password)?(object)DBNull.Value:modificado.Password);
                datos.SetearParametro("@Estado", modificado.Estado);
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

    }
}
