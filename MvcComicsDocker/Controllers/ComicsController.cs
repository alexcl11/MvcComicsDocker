using Microsoft.AspNetCore.Mvc;
using MvcComicsDocker.Models;
using MvcComicsDocker.Repositories;
using System.Threading.Tasks;

namespace MvcComicsDocker.Controllers
{
    public class ComicsController : Controller
    {
        private RepositoryComics repo;
        public ComicsController(RepositoryComics repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Comic> comics = await this.repo.GetComicsAsync();
            return View(comics);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(string nombre, string imagen)
        {
            await this.repo.InsertarComicAsync(nombre, imagen);
            ViewData["MENSAJE"] = "Se ha creado correctamente";
            return View();
        }

    }
}
