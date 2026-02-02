using System.Configuration;
using MySql.Data.MySqlClient;

namespace Assignment.Persistence.MySql
{
   
    public abstract class MySqlDatabaseGateway
    {
        protected MySqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["StationeryDb"].ConnectionString;
            var conn = new MySqlConnection(connStr);
            conn.Open();
            return conn;
        }
    }
}
