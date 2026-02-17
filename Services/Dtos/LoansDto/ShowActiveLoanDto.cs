using Services.Dtos.BooksDto;
namespace Services.Dtos.LoansDto
{
    public class ShowActiveLoanDto
    {
        public int Id { get; set; }
        public required ShowBookDto Book { get; set; }
        public required string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
    }
}
