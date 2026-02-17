using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class Book: BaseEntity
    {
        [Required, MaxLength(70)]
        public required string Title { get; set; }
        public int PublishYear { get; set; }
        public int AuthorId { get; set; }
        public required Author Author { get; set; }
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
