using GameLibrary.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GameLibrary.Data
{
    public interface IGameRepository
    {
        IEnumerable<Game> GetAll(string? search = null, int? genreId = null);
        Game? GetById(int id);
        void Add(Game game);
        void Update(Game game);
        void Delete(int id);

        IEnumerable<SelectListItem> GetGenresSelectList();
        IEnumerable<SelectListItem> GetDevelopersSelectList();
    }
}