namespace Esame.Models;

public class Noleggi
{
    public int IdNoleggio { get; set; }
    public int IdUtente { get; set; }
    public DateTime DataInizio { get; set; }
    public DateTime DataRestituzione {  get; set; }
    public int Stato { get; set; }
}
