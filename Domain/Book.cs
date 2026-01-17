namespace OnlineBookStore.Domain
{
    public class Book : BaseDomainModel
    {
        public string Title { get; set; }     
        public string Author { get; set; } 
        public string Category { get; set; } 
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int Stock { get; set; }
        public string? ImageURL { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
    }
}
