namespace Services.Dtos.LoansDto
{
    public class LoansOfTheBookDto
    {
        public int Id { get; set; }
        public required string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
