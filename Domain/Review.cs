namespace OnlineBookStore.Domain
{
    public class Review : BaseDomainModel
    {
        public int BookId { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
