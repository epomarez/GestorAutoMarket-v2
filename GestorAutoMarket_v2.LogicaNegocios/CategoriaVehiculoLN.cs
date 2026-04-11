/*
    UNED I Cuatrimestre.
    Proyecto 1: Gestor AutoMarket.
    Descripcion: Este es un proyecto en C# desarrollado en Visual Studio 2022, 
    y forma parte del curso de Programación Avanzada en la UNED (Costa Rica).
    Estudiante: Edrey Pomarez.
    Fecha: 22 de Febrero del 2026
 */

using GestorAutoMarket_v2.Entidades;
using GestorAutoMarket_v2.AccesoDatos;

namespace GestorAutoMarket_v2.LogicaNegocios
{
    public class CategoriaVehiculoLN
    {
        private static int cantidadCategorias = 0;
        public static int CantidadCategorias => cantidadCategorias;
        public static bool AddCategoriaVehiculo(CategoriaVehiculo categoria)
        {
            try
            {
                if (categoria == null) return false;
                cantidadCategorias++;
                return AccesoDatos.CategoriaVehiculoData.Add(categoria);
                // AccesoDatos.DataAccess.addCategoriaVehiculo(categoria);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar la categoría de vehículo: " + ex.Message);
            }
        }

        public static List<CategoriaVehiculo> GetCategoriasVehiculo()
        {
            try
            {
                return (List <CategoriaVehiculo>)AccesoDatos.CategoriaVehiculoData.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener lista de categorías de vehículos: " + ex.Message);
            }
        }
    }
}
