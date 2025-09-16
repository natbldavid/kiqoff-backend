namespace KiqoffAppAPIs.DTOs
{
    public class GameDto
    {
        public int Id { get; set; }

        // Basic match info
        public string OpponentName { get; set; }
        public DateTime KickoffAt { get; set; }
        public DateTime? MeetAt { get; set; }
        public string Status { get; set; }

        // Team info
        public int TeamId { get; set; }
        public string TeamName { get; set; }

        // Season info
        public int SeasonId { get; set; }
        public string SeasonName { get; set; }

        // Competition info
        public int? CompetitionId { get; set; }
        public string CompetitionName { get; set; }

        // Venue info
        public int? VenueId { get; set; }
        public string VenueName { get; set; }
    }
}
