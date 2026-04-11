using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class VehiculoXSucursalData
    {

        public static bool Add(VehiculoXSucursal asociacion)
        {
            try
            {
                if (asociacion?.Sucursal == null || asociacion?.Vehiculo == null)
                    throw new ArgumentException("Sucursal y Vehiculo son obligatorios");

                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO VehiculoxSucursal 
                            (IdSucursal, IdVehiculo, Cantidad)
                        VALUES 
                            (@IdSucursal, @IdVehiculo, @Cantidad)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@IdSucursal", asociacion.Sucursal.IdSucursal);
                        command.Parameters.AddWithValue("@IdVehiculo", asociacion.Vehiculo.IdVehiculo);
                        command.Parameters.AddWithValue("@Cantidad", asociacion.Cantidad);

                        int rowsAffected = command.ExecuteNonQuery();

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al asociar vehículo a sucursal: " + ex.Message, ex);
            }
        }

        public static List<VehiculoXSucursal> GetAll()
        {
            var asociaciones = new List<VehiculoXSucursal>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT vs.IdSucursal, vs.IdVehiculo, vs.Cantidad,
                               s.Nombre as NombreSucursal,
                               v.Marca, v.Modelo, v.Ano, v.Precio, v.Estado
                        FROM VehiculoxSucursal vs
                        INNER JOIN Sucursal s ON vs.IdSucursal = s.IdSucursal
                        INNER JOIN Vehiculo v ON vs.IdVehiculo = v.IdVehiculo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var sucursal = new Sucursal(
                                reader.GetInt32(0),      // IdSucursal
                                reader.GetString(3),     // NombreSucursal
                                "",                      // Dirección (no necesaria aquí)
                                "",                      // Teléfono
                                0,                       // IdVendedor
                                true                     // Activo
                            );

                            var vehiculo = new Vehiculo(
                                reader.GetInt32(1),      // IdVehiculo
                                reader.GetString(4),     // Marca
                                reader.GetString(5),     // Modelo
                                reader.GetInt32(6),      // Ano
                                reader.GetDecimal(7),    // Precio
                                null,                    // Categoria (no cargada aquí)
                                reader.GetString(8)[0]   // Estado
                            );

                            var asociacion = new VehiculoXSucursal(
                                sucursal,
                                vehiculo,
                                reader.GetInt32(2)       // Cantidad
                            );

                            asociaciones.Add(asociacion);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener asociaciones VehiculoXSucursal: " + ex.Message, ex);
            }

            return asociaciones;
        }
    }
}