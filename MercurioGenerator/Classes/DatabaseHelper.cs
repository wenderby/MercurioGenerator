using System.Configuration;
using System.Data.SqlClient;

namespace MercurioGenerator.Classes
{
    public static class DatabaseHelper
    {
        private static string mercurioVariable = ConfigurationManager.AppSettings["MERCURIO"];
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(mercurioVariable);
        }
    }
}
