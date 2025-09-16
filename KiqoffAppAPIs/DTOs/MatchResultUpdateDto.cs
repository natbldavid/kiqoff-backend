namespace KiqoffAppAPIs.DTOs
{
    public class MatchResultUpdateDto
    {
        public int MatchId { get; set; }

        // Manager enters the final score manually
        public int HomeGoals { get; set; }
        public int AwayGoals { get; set; }

        // List of players who appeared / started
        public List<MatchAppearanceDto> Appearances { get; set; }

        // Optional: events for the manager's team only
        public List<MatchEventDto> TeamEvents { get; set; }
    }
}
