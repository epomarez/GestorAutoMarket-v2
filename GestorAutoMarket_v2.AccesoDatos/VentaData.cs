using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class VentaData
    {

        public static bool Add(Venta venta)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Insertar la venta
                            string queryVenta = @"
                                INSERT INTO Venta 
                                    (IdCliente, IdSucursal, IdVehiculo, FechaVenta, Monto)
                                VALUES 
                                    (@IdCliente, @IdSucursal, @IdVehiculo, @FechaVenta, @Monto)";

                            using (SqlCommand cmdVenta = new SqlCommand(queryVenta, connection, transaction))
                            {
                                cmdVenta.Parameters.AddWithValue("@IdCliente", venta.IdCliente);
                                cmdVenta.Parameters.AddWithValue("@IdSucursal", venta.IdSucursal);
                                cmdVenta.Parameters.AddWithValue("@IdVehiculo", venta.IdVehiculo);
                                cmdVenta.Parameters.AddWithValue("@FechaVenta", venta.FechaVenta);
                                cmdVenta.Parameters.AddWithValue("@Monto", venta.Monto);

                                cmdVenta.ExecuteNonQuery();
                            }

                            // Reducir stock
                            string queryStock = @"
                                UPDATE VehiculoxSucursal 
                                SET Cantidad = Cantidad - 1 
                                WHERE IdSucursal = @IdSucursal 
                                  AND IdVehiculo = @IdVehiculo 
                                  AND Cantidad > 0";

                            using (SqlCommand cmdStock = new SqlCommand(queryStock, connection, transaction))
                            {
                                cmdStock.Parameters.AddWithValue("@IdSucursal", venta.IdSucursal);
                                cmdStock.Parameters.AddWithValue("@IdVehiculo", venta.IdVehiculo);

                                int rowsAffected = cmdStock.ExecuteNonQuery();

                                if (rowsAffected == 0)
                                    throw new InvalidOperationException("No hay stock suficiente para este vehículo en la sucursal.");
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al registrar la venta: " + ex.Message, ex);
            }
        }

        public static List<Venta> GetAll()
        {
            var ventas = new List<Venta>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT IdVenta, IdCliente, IdSucursal, IdVehiculo, 
                               FechaVenta, Monto 
                        FROM Venta 
                        ORDER BY FechaVenta DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var venta = new Venta
                            {
                                IdVenta = reader.GetInt32(0),
                                IdCliente = reader.GetInt32(1),
                                IdSucursal = reader.GetInt32(2),
                                IdVehiculo = reader.GetInt32(3),
                                FechaVenta = reader.GetDateTime(4),
                                Monto = reader.GetDecimal(5)
                            };

                            ventas.Add(venta);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener ventas: " + ex.Message, ex);
            }

            return ventas;
        }
    }
}