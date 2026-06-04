using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class AlunoController : Controller
    {
        // Passo 3: Método Index() que define as ViewBag
        public IActionResult Index()
        {
            ViewBag.Nome = "Seu Nome Completo";
            ViewBag.Curso = "Análise e Desenvolvimento de Sistemas";
            ViewBag.Semestre = "1º Semestre";

            return View();
        }

        // Passo 6: Método Detalhes(int id) que recebe o ID do aluno
        public IActionResult Detalhes(int id)
        {
            ViewBag.Id = id;
            ViewBag.Nome = "Seu Nome Completo";
            ViewBag.RGM = "12345678";
            ViewBag.Campus = "Memorial";

            return View();
        }
    }
}