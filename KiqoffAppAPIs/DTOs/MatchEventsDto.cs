namespace KiqoffAppAPIs.DTOs
{
    public class MatchEventDto
    {
        public int MatchId { get; set; }
        public int PlayerId { get; set; }
        public int? RelatedPlayerId { get; set; }
        public int EventTypeId { get; set; }
        public int TeamId { get; set; }
    }

}
