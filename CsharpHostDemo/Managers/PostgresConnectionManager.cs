using WindevCsharpHostDemo.Services;

namespace WindevCsharpHostDemo.Managers
{
    /// <summary>
    /// Gestionnaire de connexion à la base de données PostgreSQL.
    /// </summary>
    public sealed class PostgresConnectionManager
    {
        public PostgresConnectionManager()
        {
        }

        /// <summary>
        /// Tente la connexion et retourne true si OK, false sinon.
        /// </summary>
        public bool TestConnection()
        {
            var service = WinDevHostRunner.Instance.GetRequiredService<IPostgresConnectionService>();
            return service.TestConnection();
        }
    }
}
