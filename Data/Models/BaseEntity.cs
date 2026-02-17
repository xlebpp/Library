namespace Data.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; } = false;
        public void SoftDelete() => IsDeleted = true;
    }
}
