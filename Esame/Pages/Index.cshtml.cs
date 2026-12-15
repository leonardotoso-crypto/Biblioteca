using Esame.Models;
using Esame.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Esame.Pages;

public class IndexModel : PageModel
{
    public IEnumerable<Utenti> Utenti {  get; set; }
    private readonly UtentiService _utentiservice;

    public IndexModel(UtentiService utentiservice)
    {
        _utentiservice = utentiservice;
    }

    public async Task OnGet()
    {
        
    }

    public async Task OnPost(object obj)
    {

    }
}
