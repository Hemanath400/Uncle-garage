namespace UsedVehicles.Api.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public byte[] PasswordHash { get; set; } = null;
        public byte[] PasswordSalt { get; set; } = null!;


        public string Role { get; set; } = "Buyer"; // Default role

        // Navigation
        public List<Vehicle>? Vehicles { get; set; }
    }
}
