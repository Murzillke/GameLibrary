using GameLibrary.Data;
using GameLibrary.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameLibrary.Controllers
{
    public class GamesController : Controller
    {
        private readonly IGameRepository _repository;

        public GamesController(IGameRepository repository)
        {
            _repository = repository;
        }

        private void FillLists()
        {
            ViewBag.Genres = _repository.GetGenresSelectList();
            ViewBag.Developers = _repository.GetDevelopersSelectList();
        }

        public IActionResult Index(string? search, int? genreId, string? sort)
        {
            ViewBag.Search = search;
            ViewBag.SelectedGenreId = genreId;
            ViewBag.Sort = sort;
            ViewBag.Genres = _repository.GetGenresSelectList();

            var games = _repository.GetAll(search, genreId);

            games = sort switch
            {
                "title_desc" => games.OrderByDescending(g => g.Title),
                "year_asc" => games.OrderBy(g => g.ReleaseYear),
                "year_desc" => games.OrderByDescending(g => g.ReleaseYear),
                "rating_asc" => games.OrderBy(g => g.Rating),
                "rating_desc" => games.OrderByDescending(g => g.Rating),
                _ => games.OrderBy(g => g.Title)
            };

            return View(games);
        }

        public IActionResult Details(int id)
        {
            var game = _repository.GetById(id);
            if (game == null) return NotFound();

            return View(game);
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillLists();
            return View(new Game { ReleaseYear = DateTime.Now.Year });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Game game)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View(game);
            }

            _repository.Add(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var game = _repository.GetById(id);
            if (game == null) return NotFound();

            FillLists();
            return View(game);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Game game)
        {
            if (!ModelState.IsValid)
            {
                FillLists();
                return View(game);
            }

            _repository.Update(game);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var game = _repository.GetById(id);
            if (game == null) return NotFound();

            return View(game);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _repository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}