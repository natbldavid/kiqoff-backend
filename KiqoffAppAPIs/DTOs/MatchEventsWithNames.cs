namespace KiqoffAppAPIs.DTOs
{
    public class MatchEventWithNamesDto
    {
        public int MatchId { get; set; }

        // Player details
        public int PlayerId { get; set; }
        public string PlayerUsername { get; set; }

        public int? RelatedPlayerId { get; set; }
        public string RelatedPlayerUsername { get; set; }

        // Event type
        public int EventTypeId { get; set; }
        public string EventTypeName { get; set; }

        public int TeamId { get; set; }
    }
}
