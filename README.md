```sql
  CREATE TABLE dbo.Noleggi (
    IdNoleggio INT NOT NULL,
    CONSTRAINT PK_Noleggi PRIMARY KEY (IdNoleggio),
    IdUtente INT NOT NULL,
    FOREIGN KEY (IdUtente) REFERENCES Utenti(IdUtente),
    DataInizio DATE NOT NULL,
    DataRestituzione DATE,
    Stato SMALLINT NOT NULL,  -- ES 0 = aperto, 1= restituito
    CONSTRAINT CK_Noleggio_Stato CHECK (
        (stato IN (0) AND DataRestituzione IS NULL)
        OR
        (stato IN (1) AND DataRestituzione IS NOT NULL))
);
GO

CREATE TABLE dbo.NoleggioLibri (
    IdNoleggioLibro INT NOT NULL,
    CONSTRAINT PK_NoleggioLibri PRIMARY KEY (IdNoleggioLibro),
    IdNoleggio INT NOT NULL,
    FOREIGN KEY (IdNoleggio) REFERENCES Noleggi(IdNoleggio),
    IdLibro INT NOT NULL,
    FOREIGN KEY (IdLibro) REFERENCES Libri(IdLibro),
);
GO
```
<p>Aggiungere questo script sql dopo la tabella libri nello script originale</p>
