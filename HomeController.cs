using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Passo 5: Adicione um método Sobre() no HomeController
        public IActionResult Sobre()
        {
            return View();
        }
    }
}