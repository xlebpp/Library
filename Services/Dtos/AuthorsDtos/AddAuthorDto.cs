using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.AuthorsDtos
{
    public class AddAuthorDto
    {
        [Required(ErrorMessage ="ФИО автора обязательно")]
        [MaxLength(50, ErrorMessage ="Длина ФИО не должна превышать 50 символов")]
        [RegularExpression(@"^[A-ZА-ЯЁ][a-zа-яё]+(?: [A-ZА-ЯЁ][a-zа-яё]+)*$", 
            ErrorMessage ="ФИО не должно содержать двойных пробелов и спецсимволов. Все слова должны начинаться с заглавной буквы")]
        public required string FullName { get; set; }
        [Range(0,2025)]
        public int BirthYear { get; set; }
    }
}
