namespace KiqoffAppAPIs.DTOs
{
    public class PositionLookupDto
    {
        public int Id { get; set; }
        public string Code { get; set; }   // e.g., "GK"
        public string Name { get; set; }   // e.g., "Goalkeeper"
    }
}