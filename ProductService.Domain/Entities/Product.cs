using ProductService.Domain.Common;

namespace ProductService.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }
        public bool IsActive { get; private set; } = true;

        public Product(string name, string description, decimal price, int stockQuantity)
        {
            SetName(name);
            SetDescription(description);
            SetPrice(price);
            SetStock(stockQuantity);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            Name = name;
        }

        public void SetDescription(string description)
        {
            if (description.Length > 500)
                throw new ArgumentException("Description cannot exceed 500 characters.");
            Description = description;
        }

        public void SetPrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero.");
            if (price > 1_000_000)
                throw new ArgumentException("Price cannot exceed 1,000,000.");
            Price = price;
        }

        public void SetStock(int stock)
        {
            if (stock < 0)
                throw new ArgumentException("Stock cannot be negative.");
            StockQuantity = stock;
            IsActive = stock > 0; 
        }

        
        public void UpdateDetails(string name, string description, decimal price)
        {
            SetName(name);
            SetDescription(description);
            SetPrice(price);
            UpdatedAt = DateTime.UtcNow;
        }

        
        public void AdjustStock(int quantityChange)
        {
            if (StockQuantity + quantityChange < 0)
                throw new InvalidOperationException("Cannot reduce stock below zero.");

            StockQuantity += quantityChange;
            IsActive = StockQuantity > 0;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
