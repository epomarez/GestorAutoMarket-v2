using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class ClienteData
    {
        public static bool Add(Cliente cliente)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    // Generar nuevo ID
                    string queryMax = "SELECT ISNULL(MAX(IdCliente), 0) + 1 FROM Cliente";
                    int nuevoId;

                    using (SqlCommand cmdMax = new SqlCommand(queryMax, connection))
                    {
                        nuevoId = (int)cmdMax.ExecuteScalar();
                    }

                    string queryInsert = @"
                        INSERT INTO Cliente 
                            (IdCliente, Identificacion, NombreCompleto, FechaNacimiento, FechaRegistro, Activo)
                        VALUES 
                            (@IdCliente, @Identificacion, @NombreCompleto, @FechaNacimiento, @FechaRegistro, @Activo)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@IdCliente", nuevoId);
                        command.Parameters.AddWithValue("@Identificacion", cliente.Identificacion);
                        command.Parameters.AddWithValue("@NombreCompleto", cliente.NombreCompleto);
                        command.Parameters.AddWithValue("@FechaNacimiento", cliente.FechaNacimiento);
                        command.Parameters.AddWithValue("@FechaRegistro", cliente.FechaRegistro);
                        command.Parameters.AddWithValue("@Activo", cliente.Activo);

                        int rowsAffected = command.ExecuteNonQuery();

                        cliente.Id = nuevoId;

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar cliente: " + ex.Message, ex);
            }
        }

        public static List<Cliente> GetAll()
        {
            var clientes = new List<Cliente>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT IdCliente, Identificacion, NombreCompleto, 
                               FechaNacimiento, FechaRegistro, Activo 
                        FROM Cliente";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cliente = new Cliente(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.GetString(2),
                                reader.GetDateTime(3),
                                reader.GetDateTime(4)
                            );
                            cliente.Activo = reader.GetBoolean(5);

                            clientes.Add(cliente);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener clientes: " + ex.Message, ex);
            }

            return clientes;
        }
    }
}