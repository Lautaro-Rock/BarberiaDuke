using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioInsumo
    {
        public void NuevoInsumo(Insumo Insumo)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearProcedimiento("sp_NuevoInsumoDuke");
                accesoDatos.SetearParametro("@Nombre", Insumo.Nombre);
                accesoDatos.SetearParametro("@Marca", Insumo.Marca);
                accesoDatos.SetearParametro("@Stock", Insumo.Stock);
                accesoDatos.SetearParametro("@FechaIngreso", Insumo.FechaIngreso);
                accesoDatos.SetearParametro("@Precio", Insumo.Precio);
                accesoDatos.EjecutarAccion();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Insumo> ListarInsumos()
        {
            List<Insumo> lista = new List<Insumo>();
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearConsulta("SELECT * FROM Vw_ListarInsumos;");
                accesoDatos.EjecutarLectura();
                while (accesoDatos.Lector.Read())
                {
                    Insumo aux = new Insumo();
                    aux.Identificador = (int)accesoDatos.Lector["IdInsumo"];
                    aux.Nombre = (string)accesoDatos.Lector["NombreInsumo"];
                    aux.Marca = (string)accesoDatos.Lector["Marca"];
                    aux.Stock = (int)accesoDatos.Lector["Stock"];
                    aux.FechaIngreso = (DateTime)accesoDatos.Lector["FechaIngreso"];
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

        public void EditarInsumo(Insumo Insumo)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearProcedimiento("sp_EditarInsumo");
                accesoDatos.SetearParametro("@IdInsumo", Insumo.Identificador);
                accesoDatos.SetearParametro("@NombreInsumo", string.IsNullOrWhiteSpace(Insumo.Nombre)?(object)DBNull.Value:Insumo.Nombre);
                accesoDatos.SetearParametro("@MarcaInsumo", string.IsNullOrWhiteSpace(Insumo.Marca) ? (object)DBNull.Value : Insumo.Marca);
                accesoDatos.SetearParametro("@Stock", Insumo.Stock);
                accesoDatos.SetearParametro("@FechaIngreso", Insumo.FechaIngreso);
                accesoDatos.SetearParametro("@Precio", Insumo.Precio);
                accesoDatos.EjecutarAccion();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }   
    }
}
