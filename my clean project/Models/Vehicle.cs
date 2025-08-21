namespace UsedVehicles.Api.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }
        public int Mileage { get; set; }
        public string FuelType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Foreign key
        public int? SellerId { get; set; }  // Add ? to make it nullable
        public User? Seller { get; set; }
    }
}
