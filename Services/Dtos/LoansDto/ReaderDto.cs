using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.LoansDto
{
    public class ReaderDto
    {
        [Required, MaxLength(50)]
        public required string Name { get; set; }
        public int TotalBooks { get; set; }
    }
}
