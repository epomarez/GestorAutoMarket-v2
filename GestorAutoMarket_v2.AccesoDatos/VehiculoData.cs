using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class VehiculoData
    {

        public static bool Add(Vehiculo vehiculo)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    // Generar nuevo ID
                    string queryMax = "SELECT ISNULL(MAX(IdVehiculo), 0) + 1 FROM Vehiculo";
                    int nuevoId;

                    using (SqlCommand cmdMax = new SqlCommand(queryMax, connection))
                    {
                        nuevoId = (int)cmdMax.ExecuteScalar();
                    }

                    string queryInsert = @"
                        INSERT INTO Vehiculo 
                            (IdVehiculo, Marca, Modelo, Ano, Precio, IdCategoria, Estado)
                        VALUES 
                            (@IdVehiculo, @Marca, @Modelo, @Ano, @Precio, @IdCategoria, @Estado)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@IdVehiculo", nuevoId);
                        command.Parameters.AddWithValue("@Marca", vehiculo.Marca);
                        command.Parameters.AddWithValue("@Modelo", vehiculo.Modelo);
                        command.Parameters.AddWithValue("@Ano", vehiculo.Anio);          
                        command.Parameters.AddWithValue("@Precio", vehiculo.Precio);
                        command.Parameters.AddWithValue("@IdCategoria", vehiculo.CategoriaId);
                        command.Parameters.AddWithValue("@Estado", vehiculo.Estado);

                        int rowsAffected = command.ExecuteNonQuery();

                        vehiculo.IdVehiculo = nuevoId;

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar vehículo: " + ex.Message, ex);
            }
        }

        /// <summary>
        /// Obtiene todos los vehículos
        /// </summary>
        public static List<Vehiculo> GetAll()
        {
            var vehiculos = new List<Vehiculo>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT v.IdVehiculo, v.Marca, v.Modelo, v.Ano, v.Precio, 
                               v.IdCategoria, v.Estado, c.NombreCategoria, c.Descripcion
                        FROM Vehiculo v
                        LEFT JOIN CategoriaVehiculo c ON v.IdCategoria = c.IdCategoria";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var categoria = new CategoriaVehiculo(
                                reader.GetInt32(5),                    // IdCategoria
                                reader.GetString(7),                   // NombreCategoria
                                reader.IsDBNull(8) ? null : reader.GetString(8)
                            );

                            var vehiculo = new Vehiculo(
                                reader.GetInt32(0),      // IdVehiculo
                                reader.GetString(1),     // Marca
                                reader.GetString(2),     // Modelo
                                reader.GetInt32(3),      // Ano
                                reader.GetDecimal(4),    // Precio
                                categoria,
                                reader.GetString(6)[0]   // Estado (char 'N' o 'U')
                            );

                            vehiculos.Add(vehiculo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener vehículos: " + ex.Message, ex);
            }

            return vehiculos;
        }
    }
}