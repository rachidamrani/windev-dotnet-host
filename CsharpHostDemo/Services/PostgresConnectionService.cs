using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System;

namespace WindevCsharpHostDemo.Services
{
    internal sealed class PostgresConnectionService : IPostgresConnectionService
    {
        private readonly string _connectionString;

        internal PostgresConnectionService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("Postgres");
            if (string.IsNullOrWhiteSpace(_connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'Postgres' introuvable dans la configuration embarquée.");
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    connection.QuerySingle<int>("SELECT 1");
                }

                AppLogger.Write("postgres_connection.log", "Connexion PostgreSQL réussie (base windevapp).");
                return true;
            }
            catch (Exception ex)
            {
                AppLogger.Write("postgres_connection.log", "Échec de la connexion PostgreSQL : " + ex.Message);
                return false;
            }
        }
    }
}
