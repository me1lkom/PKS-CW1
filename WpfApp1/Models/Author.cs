using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        public DateTime? BirthDate { get; set; }

        [MaxLength(50)]
        public string? Country { get; set; }

        // Связь многие-ко-многим с Book через связующую таблицу
        public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();

        public string FullName => $"{LastName} {FirstName}";
    }
}