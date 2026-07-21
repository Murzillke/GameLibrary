using GameLibrary.Data;
using GameLibrary.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly IGameRepository _repository;
        private const string FavoritesKey = "FavoriteGames";

        public FavoritesController(IGameRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var ids = HttpContext.Session.GetObject<List<int>>(FavoritesKey) ?? new List<int>();
            var games = ids
                .Select(id => _repository.GetById(id))
                .Where(g => g != null)!
                .ToList();

            return View(games);
        }

        [HttpPost]
        public IActionResult Add(int id)
        {
            var ids = HttpContext.Session.GetObject<List<int>>(FavoritesKey) ?? new List<int>();

            if (!ids.Contains(id))
            {
                ids.Add(id);
                HttpContext.Session.SetObject(FavoritesKey, ids);
            }

            return RedirectToAction("Index", "Games");
        }

        [HttpPost]
        public IActionResult Remove(int id)
        {
            var ids = HttpContext.Session.GetObject<List<int>>(FavoritesKey) ?? new List<int>();
            if (!ids.Contains(id))
            if (ids.Contains(id))
            {
                ids.Remove(id);
                HttpContext.Session.SetObject(FavoritesKey, ids);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Clear()
        {
            HttpContext.Session.Remove(FavoritesKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
