using GameLibrary.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GameLibrary.Data
{
    public class EfGameRepository : IGameRepository
    {
        private readonly GameLibraryContext _context;

        public EfGameRepository(GameLibraryContext context)
        {
            _context = context;
        }

        public IEnumerable<Game> GetAll(string? search = null, int? genreId = null)
        {
            IQueryable<Game> query = _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Developer);

            if (!string.IsNullOrWhiteSpace(search))
            {
                string lowered = search.ToLower();

                query = query.Where(g =>
                    g.Title.ToLower().Contains(lowered) ||
                    (g.Developer != null && g.Developer.Name.ToLower().Contains(lowered)));
            }

            if (genreId.HasValue)
            {
                query = query.Where(g => g.GenreId == genreId.Value);
            }

            return query.OrderBy(g => g.Title).ToList();
        }

        public Game? GetById(int id)
        {
            return _context.Games
                .Include(g => g.Genre)
                .Include(g => g.Developer)
                .FirstOrDefault(g => g.Id == id);
        }

        public void Add(Game game)
        {
            _context.Games.Add(game);
            _context.SaveChanges();
        }

        public void Update(Game game)
        {
            _context.Games.Update(game);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var game = _context.Games.Find(id);
            if (game != null)
            {
                _context.Games.Remove(game);
                _context.SaveChanges();
            }
        }

        public IEnumerable<SelectListItem> GetGenresSelectList()
        {
            return _context.Genres
                .OrderBy(g => g.Name)
                .Select(g => new SelectListItem
                {
                    Value = g.Id.ToString(),
                    Text = g.Name
                })
                .ToList();
        }

        public IEnumerable<SelectListItem> GetDevelopersSelectList()
        {
            return _context.Developers
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToList();
        }
    }
}