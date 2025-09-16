using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioTurno
    {
        public void nuevoTurno(Turno Turno)
        {
			AccesoDatos datos = new AccesoDatos();
			try
			{
				datos.SetearProcedimiento("sp_NewTurno");
				datos.SetearParametro("@idBarbero", Turno.IdBarbero);
                datos.SetearParametro("@idTipoCorte", Turno.IdTipoCorte);
                datos.SetearParametro("@idCliente", Turno.idCliente);
                datos.SetearParametro("@FechaEstado", Turno.Fecha);
                datos.SetearParametro("@PrecioFinal", Turno.PrecioFinal);
                datos.SetearParametro("@Estado", Turno.Estado);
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

        public List<Turno> ListarTurnos()
        {
           
            AccesoDatos Datos = new AccesoDatos();
            List<Turno>lista= new List<Turno>();    
            try
            {
                Datos.SetearConsulta("SELECT * FROM Vw_ListarTurnos;");
                Datos.EjecutarLectura();
                while (Datos.Lector.Read())
                {
                    Turno Turno = new Turno();
                    Turno.idTurno = (int)Datos.Lector["N_Corte"];
                    Turno.NombreBarbero = (string)Datos.Lector["Barbero"];
                    Turno.NombreCliente = (string)Datos.Lector["Nombre"];
                    Turno.Fecha = (DateTime)Datos.Lector["FechaHora"];
                    Turno.PrecioFinal = (decimal)Datos.Lector["PrecioFinal"];
                    Turno.Estado = (bool)Datos.Lector["Estado"];

                    lista.Add(Turno);
                }
                return lista;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                Datos.CerrarConexion();
            }
        }

        public void EliminarTurno(Turno Turno)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearProcedimiento("sp_EliminarTurno");
                accesoDatos.SetearParametro("idTurno", Turno.idTurno);
                accesoDatos.EjecutarAccion();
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

        public void EditarTurno(Turno Turno) 
        {
            AccesoDatos datos= new AccesoDatos();   
            try
            {
                datos.SetearProcedimiento("sp_EditarTurno");
                datos.SetearParametro("@IdTurno", Turno.idTurno);
                datos.SetearParametro("@IdBarbero", Turno.IdBarbero);
                datos.SetearParametro("@IdTipoCorte", Turno.IdTipoCorte);
                datos.SetearParametro("@IdCliente", Turno.idCliente);
                datos.SetearParametro("@Estado", Turno.Estado);
                datos.SetearParametro("@FechaHora", Turno.Fecha);
                datos.SetearParametro("@PrecioServicio", Turno.PrecioFinal);
                datos.EjecutarAccion();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
            
    }
}
