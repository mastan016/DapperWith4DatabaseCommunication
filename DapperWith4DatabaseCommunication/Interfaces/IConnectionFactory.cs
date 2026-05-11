using Microsoft.Data.SqlClient;

namespace DapperWith4DatabaseCommunication.Interfaces
{
    public interface IConnectionFactory
    {

        SqlConnection MidLandSqlConnectionString();
        SqlConnection Northwind_DBSqlConnectionString();
        SqlConnection HotelmanagementSqlConnectionString();



    }
}
