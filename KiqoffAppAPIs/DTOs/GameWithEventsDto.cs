namespace KiqoffAppAPIs.DTOs
{
    public class GameWithEventsDto
    {
        public int MatchId { get; set; }
        public string OpponentName { get; set; }
        public DateTime KickoffAt { get; set; }
        public string Status { get; set; }

        // Final score
        public int? HomeGoals { get; set; }
        public int? AwayGoals { get; set; }

        // Events
        public List<EventDetailDto> Events { get; set; }
    }
}
