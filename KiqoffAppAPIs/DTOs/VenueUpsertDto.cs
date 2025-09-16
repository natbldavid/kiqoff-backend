namespace KiqoffAppAPIs.DTOs
{
    public class VenueUpsertDto
    {
        public string Name { get; set; } = null!;
        public string? Address { get; set; }   // optional
    }
}
