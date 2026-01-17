using OnlineBookStore.Domain;

namespace OnlineBookStore.Services
{
    public class CartItem
    {
        public Book Book { get; set; } = null!;
        public int Quantity { get; set; }
        public decimal Subtotal => Book.Price * Quantity;
    }

    public class CartService
    {
        private readonly List<CartItem> _items = new();

        public event Action? OnChange;

        public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

        public int TotalItems => _items.Sum(i => i.Quantity);

        public decimal TotalPrice => _items.Sum(i => i.Subtotal);

        public void AddToCart(Book book, int quantity = 1)
        {
            var existingItem = _items.FirstOrDefault(i => i.Book.Id == book.Id);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new CartItem { Book = book, Quantity = quantity });
            }

            NotifyStateChanged();
        }

        public void RemoveFromCart(int bookId)
        {
            var item = _items.FirstOrDefault(i => i.Book.Id == bookId);
            if (item != null)
            {
                _items.Remove(item);
                NotifyStateChanged();
            }
        }

        public void UpdateQuantity(int bookId, int quantity)
        {
            var item = _items.FirstOrDefault(i => i.Book.Id == bookId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    _items.Remove(item);
                }
                else
                {
                    item.Quantity = Math.Min(quantity, item.Book.Stock);
                }
                NotifyStateChanged();
            }
        }

        public void ClearCart()
        {
            _items.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
