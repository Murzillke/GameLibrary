using System.ComponentModel.DataAnnotations;

namespace GameLibrary.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Жанр")]
        public string Name { get; set; } = string.Empty;

        public List<Game> Games { get; set; } = new();
    }
}