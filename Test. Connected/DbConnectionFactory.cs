using System.Data.Common;
using Npgsql;

namespace Test
{
    public static class DbConnectionFactory
    {
      
        private const string ConnectionString = 
            "Host=localhost;Port=5437;Username=postgres;Password=1234;Database=bbq_db;Search Path=test_schema";

        public static NpgsqlConnection GetPostgreSqlConnection()
        {
            
            return new NpgsqlConnection(ConnectionString);
        }
    }
}