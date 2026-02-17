using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.LoansDto
{
    public class AddLoanDto
    {
        public int BookId { get; set; }
        [Required, MaxLength(50)]
        public required string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
    }
}
