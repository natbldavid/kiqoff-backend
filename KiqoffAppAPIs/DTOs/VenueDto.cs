namespace KiqoffAppAPIs.DTOs
{
    public class VenueDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;  // e.g. "Pole Hill"
        public string? Address { get; set; }       // nullable matches your model
    }
}
