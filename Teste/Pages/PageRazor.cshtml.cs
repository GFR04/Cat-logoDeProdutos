using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using Teste.Models;

namespace Teste.Pages
{
    public class PageRazorModel : PageModel
    {
        private readonly IWebHostEnvironment _env;

        public PageRazorModel(IWebHostEnvironment env)
        {
            _env = env;
            Produtos = new List<Produto>();
        }

        [BindProperty]
        public List<Produto> Produtos { get; set; } = new List<Produto>();

        public void OnGet()
        {

            string caminhoArquivo = Path.Combine(_env.ContentRootPath, "dados.json");

            if (System.IO.File.Exists(caminhoArquivo))
            {
                try
                {
                    string jsonString = System.IO.File.ReadAllText(caminhoArquivo);
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    Produtos = JsonSerializer.Deserialize<List<Produto>>(jsonString, options) ?? new List<Produto>();
                }
                catch (JsonException ex)
                {
                    // Trate erros de desserialização aqui, se o JSON estiver mal formatado
                    // Logue o erro: Console.WriteLine($"Erro ao desserializar JSON: {ex.Message}");
                }
            }
        }
    }
}