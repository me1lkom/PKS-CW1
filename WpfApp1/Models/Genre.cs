using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = null!;

        [MaxLength(200)]
        public string? Description { get; set; }

        // Связь многие-ко-многим с Book через связующую таблицу
        public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
    }
}