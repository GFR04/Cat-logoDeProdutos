using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using Teste.Models;
namespace Teste.Pages;

public class IndexModel : PageModel
{
    private readonly IWebHostEnvironment _env;

    public IndexModel(IWebHostEnvironment env)
    {
        _env = env;
        Produtos = new List<Produto>();
    }

    public List<Produto> Produtos { get; set; }

    public void OnGet()
    {
        string caminhoArquivo = Path.Combine(_env.ContentRootPath, "dados.json");

        if (System.IO.File.Exists(caminhoArquivo))
        {
            string jsonString = System.IO.File.ReadAllText(caminhoArquivo);
            Produtos = JsonSerializer.Deserialize<List<Produto>>(jsonString)
                       ?? new List<Produto>();
        }
    }
}
