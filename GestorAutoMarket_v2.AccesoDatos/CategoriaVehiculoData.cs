using System.Data.SqlClient;
using GestorAutoMarket_v2.Entidades;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public class CategoriaVehiculoData
    {
        public static bool Add(CategoriaVehiculo categoria)
        {
            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();

                    // Generar nuevo ID
                    string queryMax = "SELECT ISNULL(MAX(IdCategoria), 0) + 1 FROM CategoriaVehiculo";
                    int nuevoId;

                    using (SqlCommand cmdMax = new SqlCommand(queryMax, connection))
                    {
                        nuevoId = (int)cmdMax.ExecuteScalar();
                    }

                    string queryInsert = @"
                        INSERT INTO CategoriaVehiculo (IdCategoria, NombreCategoria, Descripcion)
                        VALUES (@IdCategoria, @NombreCategoria, @Descripcion)";

                    using (SqlCommand command = new SqlCommand(queryInsert, connection))
                    {
                        command.Parameters.AddWithValue("@IdCategoria", nuevoId);
                        command.Parameters.AddWithValue("@NombreCategoria", categoria.NombreCategoria);
                        command.Parameters.AddWithValue("@Descripcion",
                            string.IsNullOrEmpty(categoria.Descripcion) ? (object)DBNull.Value : categoria.Descripcion);

                        int rowsAffected = command.ExecuteNonQuery();

                        categoria.IdCategoria = nuevoId;

                        return rowsAffected == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar categoría: " + ex.Message, ex);
            }
        }

        public static List<CategoriaVehiculo> GetAll()
        {
            var categorias = new List<CategoriaVehiculo>();

            try
            {
                using (SqlConnection connection = ConnectionHelper.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT IdCategoria, NombreCategoria, Descripcion FROM CategoriaVehiculo";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var cat = new CategoriaVehiculo(
                                reader.GetInt32(0),
                                reader.GetString(1),
                                reader.IsDBNull(2) ? null : reader.GetString(2)
                            );
                            categorias.Add(cat);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener categorías: " + ex.Message, ex);
            }

            return categorias;
        }
    }
}