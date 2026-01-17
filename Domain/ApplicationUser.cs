using Microsoft.AspNetCore.Identity;
using OnlineBookStore.Domain;

namespace OnlineBookStore.Domain
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateUpdated { get; set; }
        public virtual ICollection<Review>? Reviews { get; set; }
        public virtual ICollection<Purchase>? Purchases { get; set; }
        public virtual ICollection<Feedback>? Feedbacks { get; set; }
    }

}
