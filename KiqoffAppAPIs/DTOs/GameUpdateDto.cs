namespace KiqoffAppAPIs.DTOs
{
    public class GameUpdateDto
    {
        public int MatchId { get; set; }                // Identify which match to update
        public string OpponentName { get; set; }
        public int? VenueId { get; set; }
        public DateTime? KickoffAt { get; set; }
        public DateTime? MeetAt { get; set; }
        public string Status { get; set; }
        public List<int> UpdatedPlayerIds { get; set; } // Update invited/available players
    }
}
