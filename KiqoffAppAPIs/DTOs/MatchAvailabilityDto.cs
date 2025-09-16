namespace KiqoffAppAPIs.DTOs
{
    public class MatchAvailabilityDto
    {
        public int MatchId { get; set; }
        public List<PlayerSelectionDto> Players { get; set; }
    }
}
