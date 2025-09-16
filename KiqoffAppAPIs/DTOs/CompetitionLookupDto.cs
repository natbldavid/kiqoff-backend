namespace KiqoffAppAPIs.DTOs
{
    public class CompetitionLookupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }   // e.g., "League", "Pre-Season", "Cup"
        public string Type { get; set; }   // from your Competition model
    }
}
