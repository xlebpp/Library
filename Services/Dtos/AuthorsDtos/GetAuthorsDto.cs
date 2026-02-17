namespace Services.Dtos.AuthorsDtos
{
    public class GetAuthorsDto:AddAuthorDto
    {
        public int Id { get; set; }
        public int NumberOfBooks { get; set; }
    }
}
