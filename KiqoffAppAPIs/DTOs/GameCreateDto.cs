namespace KiqoffAppAPIs.DTOs
{
    public class GameCreateDto
    {
        // Basic match info
        public int TeamId { get; set; }                 // Which team is playing
        public string OpponentName { get; set; }        // Who we are playing against
        public int SeasonId { get; set; }               // Which season
        public int? CompetitionId { get; set; }         // Optional competition
        public int? VenueId { get; set; }               // Optional venue
        public DateTime KickoffAt { get; set; }         // Kickoff time
        public DateTime? MeetAt { get; set; }           // Optional meeting time
        public string Status { get; set; }              // Scheduled / Postponed / Finished

        // Optional: initial list of players invited
        public List<int> InvitedPlayerIds { get; set; } // Used to pre-populate match_availability
    }
}
