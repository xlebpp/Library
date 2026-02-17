using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class Genre: BaseEntity
    {
        [Required]
        [MaxLength(55)]
        public required string Name { get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();

    }
}
