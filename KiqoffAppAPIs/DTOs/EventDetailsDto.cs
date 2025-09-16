namespace KiqoffAppAPIs.DTOs
{
    public class EventDetailDto
    {
        public string EventType { get; set; }      // "Goal", "Assist", "Yellow card", etc.
        public string PlayerName { get; set; }
        public string RelatedPlayerName { get; set; }  // Assister if any
        public string TeamName { get; set; }
    }
}
