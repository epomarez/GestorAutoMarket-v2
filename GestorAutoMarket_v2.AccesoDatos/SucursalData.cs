using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class SucursalData
    {
        public static bool Add(Sucursal sucursal)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string queryMax = "SELECT ISNULL(MAX(IdSucursal), 0) + 1 FROM Sucursal";
                    int nuevoId;

                    using (SqlCommand cmdMax = new SqlCommand(queryMax, connection))
                    {
                        nuevoId = (int)cmdMax.ExecuteScalar();
                    }

                    string queryInsert = @"
                        INSERT INTO Sucursal 
                            (IdSucursal, Nombre, Direccion, Telefono, IdVendedor, Activo)
                        VALUES 
                            (@IdSucursal, @Nombre, @Direccion, @Telefono, @IdVendedor, @Activo)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@IdSucursal", nuevoId);
                        command.Parameters.AddWithValue("@Nombre", sucursal.Nombre);
                        command.Parameters.AddWithValue("@Direccion", sucursal.Direccion);
                        command.Parameters.AddWithValue("@Telefono", sucursal.Telefono ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@IdVendedor", sucursal.IdVendedor);
                        command.Parameters.AddWithValue("@Activo", sucursal.Activo);

                        int rowsAffected = command.ExecuteNonQuery();

                        sucursal.IdSucursal = nuevoId;

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar sucursal: " + ex.Message, ex);
            }
        }

        public static List<Sucursal> GetAll()
        {
            var sucursales = new List<Sucursal>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT s.IdSucursal, s.Nombre, s.Direccion, s.Telefono, 
                               s.IdVendedor, s.Activo, v.NombreCompleto as EncargadoNombre
                        FROM Sucursal s
                        LEFT JOIN Vendedor v ON s.IdVendedor = v.IdVendedor";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var sucursal = new Sucursal(
                                reader.GetInt32(0),      // IdSucursal
                                reader.GetString(1),     // Nombre
                                reader.GetString(2),     // Direccion
                                reader.IsDBNull(3) ? null : reader.GetString(3), // Telefono
                                reader.GetInt32(4),      // IdVendedor
                                reader.GetBoolean(5)     // Activo
                            );

                            sucursales.Add(sucursal);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener sucursales: " + ex.Message, ex);
            }

            return sucursales;
        }
    }
}