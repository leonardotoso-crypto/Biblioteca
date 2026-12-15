using Microsoft.Data.SqlClient;
using System.Data;

namespace Esame.Services
{
    public class DbService : IAsyncDisposable
    {
        private IConfiguration _cfg;
        private SqlConnection _connection;  
        public DbService(IConfiguration cfg)
        {
            _cfg = cfg;
        }

        private async Task Create()
        {
            string connString = _cfg.GetConnectionString("Default")!;

            _connection = new SqlConnection(connString);

            await _connection.OpenAsync();
        }

        public async Task<IDbConnection> GetConnection()
        {
            if(_connection == null)
            {
                await Create();
            }

            return _connection;
        }

        public async ValueTask DisposeAsync()
        {
            await _connection.CloseAsync();
        }

    }
}
