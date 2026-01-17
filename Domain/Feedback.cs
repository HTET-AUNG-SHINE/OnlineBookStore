namespace OnlineBookStore.Domain
{
    public class Feedback : BaseDomainModel
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public bool IsResolved { get; set; }
    }
}
