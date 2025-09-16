namespace KiqoffAppAPIs.DTOs
{
    public class SeasonDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string StartDate { get; set; } = null!;
        public string EndDate { get; set; } = null!;
    }
}