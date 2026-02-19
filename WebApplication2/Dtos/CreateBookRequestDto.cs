using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Dtos
{
    public class CreateBookRequestDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [Range(0, 1000)]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }

    }
}
