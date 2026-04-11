using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class VendedorData
    {
        public static bool Add(Vendedor vendedor)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    // Generar nuevo ID
                    string queryMax = "SELECT ISNULL(MAX(IdVendedor), 0) + 1 FROM Vendedor";
                    int nuevoId;

                    using (SqlCommand cmdMax = new SqlCommand(queryMax, connection))
                    {
                        nuevoId = (int)cmdMax.ExecuteScalar();
                    }

                    string queryInsert = @"
                        INSERT INTO Vendedor 
                            (IdVendedor, Identificacion, NombreCompleto, FechaNacimiento, FechaIngreso, Telefono)
                        VALUES 
                            (@IdVendedor, @Identificacion, @NombreCompleto, @FechaNacimiento, @FechaIngreso, @Telefono)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@IdVendedor", nuevoId);
                        command.Parameters.AddWithValue("@Identificacion", vendedor.Identificacion);
                        command.Parameters.AddWithValue("@NombreCompleto", vendedor.NombreCompleto);
                        command.Parameters.AddWithValue("@FechaNacimiento", vendedor.FechaNacimiento);
                        command.Parameters.AddWithValue("@FechaIngreso", vendedor.FechaIngreso);
                        command.Parameters.AddWithValue("@Telefono",
                            string.IsNullOrEmpty(vendedor.Telefono) ? (object)DBNull.Value : vendedor.Telefono);

                        int rowsAffected = command.ExecuteNonQuery();

                        vendedor.Id = nuevoId;

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar vendedor: " + ex.Message, ex);
            }
        }

        public static List<Vendedor> GetAll()
        {
            var vendedores = new List<Vendedor>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT IdVendedor, Identificacion, NombreCompleto, 
                               FechaNacimiento, FechaIngreso, Telefono 
                        FROM Vendedor";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var vendedor = new Vendedor(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetDateTime(3),
                                reader.GetDateTime(4),
                                reader.IsDBNull(5) ? null : reader.GetString(5)
                            );

                            vendedores.Add(vendedor);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener vendedores: " + ex.Message, ex);
            }

            return vendedores;
        }
    }
}