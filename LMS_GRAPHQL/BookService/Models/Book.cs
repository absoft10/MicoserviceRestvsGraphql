using System.ComponentModel.DataAnnotations;

namespace BookService.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Author { get; set; } = string.Empty;

      //  [Required]
        public string Isbn { get; set; } = string.Empty;

     //   [Required]
        public int PublishedYear { get; set; }

      //  [MaxLength(50)]
        public string Genre { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
