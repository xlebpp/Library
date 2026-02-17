using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class Author: BaseEntity
    {
        [Required, MaxLength(50)]
        public required string FullName { get; set; }
        [Required]
        public int BirthYear { get; set; }
        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
