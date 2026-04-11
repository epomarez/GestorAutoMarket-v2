/*
    UNED I Cuatrimestre.
    Proyecto 2: Gestor AutoMarket (Cliente/Servidor)
    Descripcion: Entidad que representa una sucursal
    Estudiante: Edrey Pomarez.
    Fecha: Abril 2026
 */

namespace GestorAutoMarket_v2.Entidades
{
    public class Sucursal
    {
        public int IdSucursal { get; set; }

        public string Nombre { get; set; }                    

        public string Direccion { get; set; }

        public string Telefono { get; set; }

        public int IdVendedor { get; set; }                   

        public Vendedor Encargado { get; set; }               

        public bool Activo { get; set; }                      


        public string EncargadoNombre => Encargado?.NombreCompleto ?? "Sin encargado";

        public string EncargadoIdentificacion => Encargado?.Identificacion ?? "—";

        public Sucursal(int idSucursal, string nombre, string direccion, string telefono,
                        int idVendedor, bool activo)
        {
            IdSucursal = idSucursal;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            IdVendedor = idVendedor;
            Activo = activo;
        }

        public Sucursal(int idSucursal, string nombre, string direccion, string telefono,
                        Vendedor encargado, bool activo)
        {
            IdSucursal = idSucursal;
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            Encargado = encargado;
            IdVendedor = encargado?.Id ?? 0;
            Activo = activo;
        }
    }
}