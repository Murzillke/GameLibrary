using System.ComponentModel.DataAnnotations;

namespace GameLibrary.Models
{
    public class Game
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Назва гри")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Жанр")]
        public int GenreId { get; set; }

        public Genre? Genre { get; set; }

        [Required]
        [Display(Name = "Розробник")]
        public int DeveloperId { get; set; }

        public Developer? Developer { get; set; }

        [Required]
        [Display(Name = "Платформа")]
        public string Platform { get; set; } = string.Empty;

        [Range(1980, 2100)]
        [Display(Name = "Рік виходу")]
        public int ReleaseYear { get; set; }

        [Range(0, 10)]
        [Display(Name = "Рейтинг")]
        public double? Rating { get; set; }

        [Display(Name = "Опис")]
        public string? Description { get; set; }
    }
}