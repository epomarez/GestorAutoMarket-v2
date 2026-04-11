using System;
using System.Configuration;
using System.Data.SqlClient;

namespace GestorAutoMarket_v2.AccesoDatos
{
    public static class ConnectionHelper
    {
        private static readonly string _connectionString;

        static ConnectionHelper()
        {
            try
            {
                _connectionString = ConfigurationManager.ConnectionStrings["AutoMarketConnection"].ConnectionString;
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo leer la cadena de conexión desde App.config. Verifique que exista el archivo App.config y la entrada 'AutoMarketConnection'.", ex);
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static string ConnectionString => _connectionString;
    }
}