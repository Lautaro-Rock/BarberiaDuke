using Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModels;

namespace Negocio
{
    public class NegocioPago
    {
        public void NuevoPago(Pago Pago)
        {
            AccesoDatos accesoDatos = new AccesoDatos();
            try
            {
                accesoDatos.SetearProcedimiento("sp_NewPagoBarber");
                accesoDatos.SetearParametro("idTurno", Pago.idTurno);
                accesoDatos.SetearParametro("@FechaPago", Pago.Fecha);
                accesoDatos.SetearParametro("@MetodoPago", Pago.MetodoPago);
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

        public List<PagoDTO> ListarRecaudacionSemanal(PagoDTO fecha)
        {
            AccesoDatos datos= new AccesoDatos();
            List<PagoDTO> lista= new List<PagoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_IngresoSemanales");
                datos.SetearParametro("@FechaReferenciaSemana", fecha.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    PagoDTO listaPago = new PagoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Cliente = (string)datos.Lector["Cliente"];
                    listaPago.Servicio = (string)datos.Lector["Servicio"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.Fecha = (DateTime)datos.Lector["FechaServicio"];
                    listaPago.MetodoPago = (string)datos.Lector["MetodoPago"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];  

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PagoDTO> ListarRecaudadoMensual(PagoDTO fecha)
        {
            AccesoDatos datos = new AccesoDatos();
            List<PagoDTO> lista = new List<PagoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_ReporteMensualBarberia");
                datos.SetearParametro("@FechaReferenciaSemana", fecha.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    PagoDTO listaPago = new PagoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Cliente = (string)datos.Lector["Cliente"];
                    listaPago.Servicio = (string)datos.Lector["Servicio"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.Fecha = (DateTime)datos.Lector["FechaServicio"];
                    listaPago.MetodoPago = (string)datos.Lector["MetodoPago"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PagoDTO> ListaRecaudadoAnual(PagoDTO fecha)
        {
            AccesoDatos datos = new AccesoDatos();
            List<PagoDTO> lista = new List<PagoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_ReporteAnualBarberia");
                datos.SetearParametro("@FechaReferenciaSemana", fecha.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    PagoDTO listaPago = new PagoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Cliente = (string)datos.Lector["Cliente"];
                    listaPago.Servicio = (string)datos.Lector["Servicio"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.Fecha = (DateTime)datos.Lector["FechaServicio"];
                    listaPago.MetodoPago = (string)datos.Lector["MetodoPago"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PagoDTO> ListaRecaudadoDia(PagoDTO fecha)
        {
            AccesoDatos datos = new AccesoDatos();
            List<PagoDTO> lista = new List<PagoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_FiltrarDiaBarberia");
                datos.SetearParametro("@FechaReferenciaDia", fecha.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    PagoDTO listaPago = new PagoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Cliente = (string)datos.Lector["Cliente"];
                    listaPago.Servicio = (string)datos.Lector["Servicio"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.Fecha = (DateTime)datos.Lector["FechaServicio"];
                    listaPago.MetodoPago = (string)datos.Lector["MetodoPago"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PagoDTO> ListaRecaudadoDesdeHasta(PagoDTO fecha)
        {
            AccesoDatos datos = new AccesoDatos();
            List<PagoDTO> lista = new List<PagoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_FiltrarDesdeHasta");
                datos.SetearParametro("@FechaReferenciaDia", fecha.Fecha);
                datos.SetearParametro("@FechaReferenciaFin", fecha.FechaFin);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    PagoDTO listaPago = new PagoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Cliente = (string)datos.Lector["Cliente"];
                    listaPago.Servicio = (string)datos.Lector["Servicio"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.Fecha = (DateTime)datos.Lector["FechaServicio"];
                    listaPago.MetodoPago = (string)datos.Lector["MetodoPago"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<EgresoDTO> EgresoSemanal(EgresoDTO Egreso)
        {
            AccesoDatos datos = new AccesoDatos();
            List<EgresoDTO> lista = new List<EgresoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_EgresoSemanal");
                datos.SetearParametro("@FechaReferenciaSemana", Egreso.FechaTurno);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    EgresoDTO listaPago = new EgresoDTO();
                    listaPago.Insumo = (string)datos.Lector["Insumo"];
                    listaPago.Marca = (string)datos.Lector["Marca"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.FechaTurno = (DateTime)datos.Lector["FechaTurno"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


     public List<EgresoDTO> EgresoMensual(EgresoDTO Egreso)
        {
            AccesoDatos datos = new AccesoDatos();
            List<EgresoDTO> lista = new List<EgresoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_EgresosMensuales");
                datos.SetearParametro("@FechaReferenciaSemana", Egreso.FechaTurno);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    EgresoDTO listaPago = new EgresoDTO();
                    listaPago.Insumo = (string)datos.Lector["Insumo"];
                    listaPago.Marca = (string)datos.Lector["Marca"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.FechaTurno = (DateTime)datos.Lector["FechaTurno"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
     }

        public List<EgresoDTO> EgresoAnual(EgresoDTO Egreso)
        {
            AccesoDatos datos = new AccesoDatos();
            List<EgresoDTO> lista = new List<EgresoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_EgresosAnuales");
                datos.SetearParametro("@FechaReferencia", Egreso.FechaTurno);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    EgresoDTO listaPago = new EgresoDTO();
                    listaPago.Insumo = (string)datos.Lector["Insumo"];
                    listaPago.Marca = (string)datos.Lector["Marca"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.FechaTurno = (DateTime)datos.Lector["FechaTurno"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<EgresoDTO> FiltrarDiaEgreso(EgresoDTO Egreso)
        {
            AccesoDatos datos = new AccesoDatos();
            List<EgresoDTO> lista = new List<EgresoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_FiltrarDiaEgreso");
                datos.SetearParametro("@FechaReferenciaDia", Egreso.FechaTurno);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    EgresoDTO listaPago = new EgresoDTO();
                    listaPago.Insumo = (string)datos.Lector["Insumo"];
                    listaPago.Marca = (string)datos.Lector["Marca"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.FechaTurno = (DateTime)datos.Lector["FechaTurno"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<EgresoDTO> FiltrarEgresoDesdeHasta(EgresoDTO Egreso)
        {
            AccesoDatos datos = new AccesoDatos();
            List<EgresoDTO> lista = new List<EgresoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_FiltrarDesdeHastaEgreso");
                datos.SetearParametro("@FechaReferenciaDia", Egreso.FechaTurno);
                datos.SetearParametro("@FechaReferenciaFin", Egreso.FechaTurnoDos);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    EgresoDTO listaPago = new EgresoDTO();
                    listaPago.Insumo = (string)datos.Lector["Insumo"];
                    listaPago.Marca = (string)datos.Lector["Marca"];
                    listaPago.Precio = (decimal)datos.Lector["Precio"];
                    listaPago.FechaTurno = (DateTime)datos.Lector["FechaTurno"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<MetodoDTO> MetodoSemanal(MetodoDTO Semanal)
        {
            AccesoDatos datos = new AccesoDatos();
            List<MetodoDTO> lista = new List<MetodoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_IngresoMetodoSemanal");
                datos.SetearParametro("@FechaReferenciaSemana", Semanal.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    MetodoDTO listaPago = new MetodoDTO();
                    listaPago.Metodo = (string)datos.Lector["Metodo"];
                    listaPago.Total = (decimal)datos.Lector["Total"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<BarberoDTO> BarberoSemanalIngreso(BarberoDTO Semanal)
        {
            AccesoDatos datos = new AccesoDatos();
            List<BarberoDTO> lista = new List<BarberoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_BarberoSemanal");
                datos.SetearParametro("@FechaReferenciaSemana", Semanal.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    BarberoDTO listaPago = new BarberoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<BarberoDTO> BarberoMensualIngreso(BarberoDTO Semanal)
        {
            AccesoDatos datos = new AccesoDatos();
            List<BarberoDTO> lista = new List<BarberoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_IngresoBarberoMensual");
                datos.SetearParametro("@FechaReferenciaMes", Semanal.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    BarberoDTO listaPago = new BarberoDTO();
                    listaPago.Barbero = (string)datos.Lector["Barbero"];
                    listaPago.Acumulado = (decimal)datos.Lector["Acumulado"];

                    lista.Add(listaPago);
                }
                return lista;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public List<MetodoDTO> MetodoMensual(MetodoDTO Semanal)
        {
            AccesoDatos datos = new AccesoDatos();
            List<MetodoDTO> lista = new List<MetodoDTO>();
            try
            {
                datos.SetearProcedimiento("sp_IngresoMetodoMensual");
                datos.SetearParametro("@FechaReferenciaMes", Semanal.Fecha);
                datos.EjecutarLectura();
                while (datos.Lector.Read())
                {
                    MetodoDTO listaPago = new MetodoDTO();
                    listaPago.Metodo = (string)datos.Lector["Metodo"];
                    listaPago.Total = (decimal)datos.Lector["Total"];

                    lista.Add(listaPago);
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