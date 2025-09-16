namespace KiqoffAppAPIs.DTOs
{
    public class PlayerStatsDto
    {
        public int UserId { get; set; }
        public string Username { get; set; }

        public int Appearances { get; set; }
        public int Starts { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }
        public int YellowCards { get; set; }
        public int RedCards { get; set; }
        public int CleanSheets { get; set; }

        public string TeamName { get; set; }
        public string SeasonName { get; set; }
        public string CompetitionName { get; set; }
    }
}
