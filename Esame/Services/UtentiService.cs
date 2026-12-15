using Dapper;
using Esame.Models;
using Esame.Services;

namespace Esame.Services;

public class UtentiService
{
    private readonly DbService _db;

    public UtentiService(DbService db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Utenti>> ListUtenti(char? CodiceTessera, string? Nome, string? Cognome)
    {
        if ( CodiceTessera == null && Nome == null && Cognome == null)
        {
            Console.WriteLine("Dati non validi");
        }

        var conn = await _db.GetConnection();
        string query = "";

        if ( CodiceTessera != null)
        {
            query = "SELECT * FROM Utenti WHERE CodiceTessera = @CodiceTessera";
                
            return await conn.QueryAsync<Utenti>(query);
        }

        if (Nome != null)
        {
            query = "SELECT * FROM Utenti WHERE Nome = @Nome";

            return await conn.QueryAsync<Utenti>(query);
        }

        query = "SELECT * FROM Utenti WHERE Cognome = @Cognome";

        return await conn.QueryAsync<Utenti>(query);
    }
}
