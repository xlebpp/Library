using System.ComponentModel.DataAnnotations;

namespace Services.Dtos.GenresDto
{
    public class AddGenreDto
    {
        [Required]
        [MaxLength(50)]
        public required string Name { get; set; }
    }
}
