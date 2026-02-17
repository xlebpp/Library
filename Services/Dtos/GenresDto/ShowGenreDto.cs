using System.ComponentModel.DataAnnotations;
namespace Services.Dtos.GenresDto
{
    public class ShowGenreDto:AddGenreDto
    {
        [Required]
        public int Id { get; set; }
    }
}
