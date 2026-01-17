namespace OnlineBookStore.Domain
{
    public class Purchase : BaseDomainModel
    {
        public string ApplicationUserId { get; set; } = "";

        public string OrderNumber { get; set; } = "";

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Processing";
    }
}
