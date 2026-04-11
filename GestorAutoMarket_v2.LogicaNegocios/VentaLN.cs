/*
    UNED I Cuatrimestre.
    Proyecto 2: Gestor AutoMarket (Cliente/Servidor)
    Descripcion: Lógica de negocio para ventas
    Estudiante: Edrey Pomarez.
    Fecha: Abril 2026
 */

using GestorAutoMarket_v2.Entidades;
using GestorAutoMarket_v2.AccesoDatos;

namespace GestorAutoMarket_v2.LogicaNegocios
{
    public class VentaLN
    {
        private static int cantidadVentas = 0;

        public static int CantidadVentas => cantidadVentas;

        public static bool AddVenta(Venta venta)
        {
            try
            {
                if (venta == null) return false;

                cantidadVentas++;

                // Llamada a la nueva capa AccesoDatos
                return VentaData.Add(venta);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar la venta: " + ex.Message, ex);
            }
        }

        // Por ahora no tenemos GetAll en VentaData, pero podemos agregarlo después
        public static List<Venta> GetVentas()
        {
            try
            {
                return VentaData.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener lista de ventas: " + ex.Message, ex);
            }
        }
    }
}