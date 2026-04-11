/*
    UNED I Cuatrimestre.
    Proyecto 2: Gestor AutoMarket (Cliente/Servidor)
    Descripcion: Entidad que representa una venta realizada
    Estudiante: Edrey Pomarez.
    Fecha: Abril 2026
 */

namespace GestorAutoMarket_v2.Entidades
{
    public class Venta
    {
        public int IdVenta { get; set; }

        public int IdCliente { get; set; }
        public Cliente Cliente { get; set; }

        public int IdSucursal { get; set; }
        public Sucursal Sucursal { get; set; }

        public int IdVehiculo { get; set; }
        public Vehiculo Vehiculo { get; set; }

        public DateTime FechaVenta { get; set; }
        public decimal Monto { get; set; }

        public Venta()
        {
            FechaVenta = DateTime.Now;
        }

        public Venta(int idCliente, int idSucursal, int idVehiculo, decimal monto)
        {
            IdCliente = idCliente;
            IdSucursal = idSucursal;
            IdVehiculo = idVehiculo;
            Monto = monto;
            FechaVenta = DateTime.Now;
        }
    }
}