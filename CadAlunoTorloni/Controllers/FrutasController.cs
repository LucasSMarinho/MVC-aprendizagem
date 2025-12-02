using CadAlunoTorloni.Models;
using Microsoft.AspNetCore.Mvc;


namespace DevConnect.Controllers
{
    public class FrutasController : Controller
    {
        private readonly ILogger<FrutasController> _logger;

        public FrutasController(ILogger<FrutasController> logger)
        {
            _logger = logger;
        }

        //Criar uma lista de frutas
        // Citrica
        // Tropical
        private static List<Fruta> frutas = new List<Fruta>
        {
            new Fruta{ Id = 1, Nome = "Maça", Categoria = "Tropical", Cor = "Vermelha"},
            new Fruta{ Id = 2, Nome = "Banana", Categoria = "Tropical", Cor = "Amarela"},
            new Fruta{ Id = 3, Nome = "Laranja", Categoria = "Citrica", Cor = "Laranja"}
        };

        public IActionResult Index()
        {
            return View(frutas);
        }
        //Action para cadastrar uma fruta - Formulário
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Fruta fruta)
        {
            // Salvar no array
            fruta.Id = frutas.Max(f => f.Id) + 1;
            frutas.Add(fruta);

            // Redirecionar o usuario para o Index
            return RedirectToAction("Index");
        }
        
        public IActionResult FrutasC()
        {
            return View();
        }

        public IActionResult FrutasT()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}