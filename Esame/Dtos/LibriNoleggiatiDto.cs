namespace Esame.Dtos;

public class LibriNoleggiatiDto
{
    public int Id { get; set; }
    public int IdUtente { get; set; }
    public string Titolo { get; set; }
    public DateTime DataInizio { get; set; }
    public DateTime DataScadenza { get; set; }
    public bool Scaduto     { get; set; }
}