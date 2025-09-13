namespace AuthenticationAndAuthorization.Models
{
    public class Product
    {
        public int Id { get; set; }             // Primary Key
        public string Name { get; set; }        // Product Name
        public string Description { get; set; } // Details
        public decimal Price { get; set; }      // Price
        public int Stock { get; set; }          // Quantity
    }
}
