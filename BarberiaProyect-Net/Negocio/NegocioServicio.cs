using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioServicio
    {

        public void nuevoServicio(Servicio Servicio)
        {
			AccesoDatos accesoDatos = new AccesoDatos();

            try
			{
                accesoDatos.SetearProcedimiento("sp_NuevoServicio");    
                accesoDatos.SetearParametro("@NombreServicio",Servicio.Nombre);
                accesoDatos.SetearParametro("@PrecioServicio", Servicio.Precio);
                accesoDatos.EjecutarAccion();
            }
			catch (Exception ex)
			{

				throw ex;
			}
        }

        public List<Servicio> ListarServicios()
        {
            List<Servicio> lista = new List<Servicio>();
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearConsulta("SELECT * FROM Vw_ListarServicios;");
                accesoDatos.EjecutarLectura();
                while (accesoDatos.Lector.Read())
                {
                    Servicio aux = new Servicio();
                    aux.N_Servicio = (int)accesoDatos.Lector["N_Servicio"];
                    aux.Nombre = (string)accesoDatos.Lector["Servicio"];
                    aux.Precio = (decimal)accesoDatos.Lector["Precio"];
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
                accesoDatos.CerrarConexion();
            }
        }

        public void EditarNegocio(Servicio Servicio)
        {
            AccesoDatos datos = new AccesoDatos();

            try
            {
                datos.SetearProcedimiento("sp_EditarServicio");
                datos.SetearParametro("@IdTipoCorte", Servicio.N_Servicio);
                datos.SetearParametro("@NombreServicio", string.IsNullOrWhiteSpace(Servicio.Nombre)?(object)DBNull.Value:Servicio.Nombre);
                datos.SetearParametro("@PrecioServicio",Servicio.Precio);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void EliminarServicio(Servicio servicio)
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.SetearProcedimiento("sp_EliminarServicio");
                datos.SetearParametro("@IdServicio", servicio.N_Servicio);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
