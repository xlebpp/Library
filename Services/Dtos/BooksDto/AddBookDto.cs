using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.BooksDto
{
    public class AddBookDto
    {
        [Required(ErrorMessage ="Название обязательно")]
        [MaxLength(70, ErrorMessage ="Название не должно быть длиннее 70 символов")]
        public required string Title { get; set; }
        public int PublishYear { get; set; }
        public int AuthorId { get; set; }//проверить
    }
}
