using System.ComponentModel.DataAnnotations;

namespace Data.Models
{
    public class Loan: BaseEntity
    {
        public int BookId { get; set; }
        public required Book Book { get; set; }
        [Required, MaxLength(50)]
        public required string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
