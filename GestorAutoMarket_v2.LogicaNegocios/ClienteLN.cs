/*
    UNED I Cuatrimestre.
    Proyecto 1: Gestor AutoMarket.
    Descripcion: Este es un proyecto en C# desarrollado en Visual Studio 2022, 
    y forma parte del curso de Programación Avanzada en la UNED (Costa Rica).
    Estudiante: Edrey Pomarez.
    Fecha: 22 de Febrero del 2026
 */

using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.LogicaNegocios
{
    public class ClienteLN
    {

        private static int cantidadClientes = 0;
        public static int CantidadClientes => cantidadClientes;
        public static bool AddCliente(Cliente cliente)
        {
            try
            {
                if (cliente == null) return false;
                cantidadClientes++;
                return AccesoDatos.DataAccess.Add(Entidades.TipoEntidad.Cliente, cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar el cliente: " + ex.Message);
            }
        }

        public static Cliente[] GetClientes()
        {
            try
            {
                return (Cliente[])AccesoDatos.DataAccess.GetAll(Entidades.TipoEntidad.Cliente);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener lista de clientes: " + ex.Message);
            }
        }
    }
}
