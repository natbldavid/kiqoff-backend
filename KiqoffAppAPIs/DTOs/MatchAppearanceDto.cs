namespace KiqoffAppAPIs.DTOs
{
    public class MatchAppearanceDto
    {
        // Info about the match
        public int MatchId { get; set; }                 // From matches.id
        public string OpponentName { get; set; }        // From matches.opponent_name
        public DateTime KickoffAt { get; set; }         // From matches.kickoff_at

        // Info about the player
        public int PlayerId { get; set; }               // From users.id
        public string Username { get; set; }            // From users.username
        public string FirstName { get; set; }           // From users.first_name
        public string LastName { get; set; }            // From users.last_name
        public string AvatarUrl { get; set; }           // From users.avatar_url

        // Appearance info
        public bool Started { get; set; }               // From match_appearances.started
        public int PositionId { get; set; }            // From match_appearances.position_id
        public string PositionName { get; set; }        // From positions.name
        public string PositionCode { get; set; }        // From positions.code
    }

}
