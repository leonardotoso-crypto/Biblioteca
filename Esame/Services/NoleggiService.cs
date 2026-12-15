using Dapper;
using Esame.Dtos;
using Esame.Models;
using Esame.Services;

namespace Esame.Services;

public class NoleggiService
{
    private readonly DbService _db;

    public NoleggiService(DbService db)
    {
        _db = db;
    }

    public async Task AddNoleggio(int utenteId, List<int> libriId)
    {
        if (libriId == null || libriId.Count == 0)
            throw new ArgumentException("Selezionare almeno un libro.");

        if (libriId.Count > 3)
            throw new ArgumentException("Troppi libri selezionati, devono essere al massimo 3.");

        var libriUnivoci = libriId.Distinct().ToList();
        var conn = await _db.GetConnection();

        string queryCheck = "SELECT IdLibro FROM Libri WHERE IdLibro IN @LibriId";
        var libriTrovati = (await conn.QueryAsync<int>(queryCheck, new { LibriId = libriUnivoci })).ToList();

        if (libriTrovati.Count != libriUnivoci.Count)
            throw new Exception("Uno o più libri selezionati non sono stati trovati.");

        using var transaction = conn.BeginTransaction();
        try
        {
            string insertNoleggio = @"
            INSERT INTO dbo.Noleggi (IdUtente, DataInizio, DataRestituzione, Stato)
            VALUES (@IdUtente, @DataInizio, NULL, 0);
            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int nuovoIdNoleggio = await conn.QuerySingleAsync<int>(
                insertNoleggio,
                new { IdUtente = utenteId, DataInizio = DateTime.Today },
                transaction
            );

            string insertDettaglio = @"
            INSERT INTO dbo.NoleggioLibri (IdNoleggio, IdLibro)
            VALUES (@IdNoleggio, @IdLibro);";

            foreach (int idLibro in libriUnivoci)
            {
                await conn.ExecuteAsync(
                    insertDettaglio,
                    new { IdNoleggio = nuovoIdNoleggio, IdLibro = idLibro },
                    transaction
                );
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
