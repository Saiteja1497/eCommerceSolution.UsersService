using AutoMapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace eCommerce.Infrastructure.DbContext
{
    public class DapperDbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;
        public DapperDbContext(IConfiguration configuration)
        {
            // Initialize your Dapper context here, e.g., set up a connection string.
            // This could involve setting up a connection to a PostgreSQL database or any other database.

            _configuration = configuration;

            string? connectionString = _configuration.GetConnectionString("PostgresConnection");
            _connection = new NpgsqlConnection(connectionString);

        }

        public IDbConnection DbConnection=> _connection;
    }
}
