using Dapper;
using Esame.Dtos;
using Esame.Models;
using Esame.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Esame.Services;

public class LibriService
{
    private readonly DbService _db;

    public LibriService(DbService db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Libri>> ListLibri(string? Titolo, string? Autore, char? ISBM)
    {
        if (Titolo == null && Autore == null && ISBM == null)
        {
            throw new ArgumentException("Aggiungere almeno un dato");
        }

        var conn = await _db.GetConnection();
        string query = "";

        if (Titolo != null)
        {
            query = "SELECT * FROM Libri WHERE Titolo = @Titolo";

            return await conn.QueryAsync<Libri>(query);
        }

        if (Autore != null)
        {
            query = "SELECT * FROM Libri WHERE Autore = @Autore";

            return await conn.QueryAsync<Libri>(query);
        }

        query = "SELECT * FROM Libri WHERE ISBM = @ISBM";

        return await conn.QueryAsync<Libri>(query);
    }

    public async Task<IEnumerable<LibriNoleggiatiDto>> ListNoleggiAttivi()
    {
        var conn = await _db.GetConnection();
        string query = @"
        SELECT 
            l.IdLibro AS Id,
            n.IdUtente,
            l.Titolo,
            n.DataInizio
        FROM NoleggioLibri nl 
        JOIN Noleggi n ON nl.IdNoleggio = n.IdNoleggio
        JOIN Libri l ON nl.IdLibro = l.IdLibro
        WHERE n.Stato = 1;";

        List<LibriNoleggiatiDto> libri = (await conn.QueryAsync<LibriNoleggiatiDto>(query)).ToList();

        foreach (var libro in libri)
        {
            libro.DataScadenza = libro.DataInizio.AddDays(30);
            libro.Scaduto = libro.DataScadenza < DateTime.Now;
        }

        return libri;
    }

}
