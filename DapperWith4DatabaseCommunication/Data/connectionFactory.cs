using DapperWith4DatabaseCommunication.Interfaces;
using Microsoft.Data.SqlClient;

namespace DapperWith4DatabaseCommunication.Data
{
    public class connectionFactory : IConnectionFactory
    {
        /* If kyou want to Read the connection string from appsettings.json file, 
         * we have one predefine Interface is available in .net called Iconfiguation. we can inject It in the constructor of the 
         * connection factory class and then read and connection string */

        private readonly IConfiguration _configuration;

        public connectionFactory(IConfiguration configuration)
        {
            _configuration= configuration;
        }


        public SqlConnection HotelmanagementSqlConnectionString()
        {
            var connectionstring = Convert.ToString(_configuration.GetSection("ConnectionString:HotelManagementSqlconnectionString").Value);
            SqlConnection con = new SqlConnection(connectionstring);
            return con;
        }

        public SqlConnection MidLandSqlConnectionString()
        {
            var connectionstring = Convert.ToString(_configuration.GetSection("ConnectionString:MIDLANDSqlconnectionString").Value);
            SqlConnection con = new SqlConnection(connectionstring);
            return con;
        }

        public SqlConnection Northwind_DBSqlConnectionString()
        {
            var connectionstring = Convert.ToString(_configuration.GetSection("ConnectionString:Northwind_DBSqlconnectionString").Value);
            SqlConnection con = new SqlConnection(connectionstring);
            return con;
        }
    }
}
