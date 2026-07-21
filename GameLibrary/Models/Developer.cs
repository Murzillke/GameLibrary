using System.ComponentModel.DataAnnotations;

namespace GameLibrary.Models
{
    public class Developer
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Розробник")]
        public string Name { get; set; } = string.Empty;

        public List<Game> Games { get; set; } = new();
    }
}