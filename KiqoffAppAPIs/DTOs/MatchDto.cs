// DTOs/MatchDto.cs
using System;

namespace KiqoffAppAPIs.DTOs
{
    public class MatchDto
    {
        public int Id { get; set; }

        public string OpponentName { get; set; } = default!;
        public DateTime KickoffAt { get; set; }
        public DateTime? MeetAt { get; set; }
        public string Status { get; set; } = default!;

        public int TeamId { get; set; }
        public string? TeamName { get; set; }              // <- now nullable

        public int SeasonId { get; set; }
        public string? SeasonName { get; set; }            // <- now nullable

        public int? CompetitionId { get; set; }
        public string? CompetitionName { get; set; }       // <- now nullable

        public int? VenueId { get; set; }
        public string? VenueName { get; set; }             // <- now nullable

        public int CreatedBy { get; set; }                 // required on POST
        public string? CreatedByFullName { get; set; }     // <- now nullable (output only)

        public int? UpdatedBy { get; set; }
        public string? UpdatedByFullName { get; set; }     // <- now nullable (output only)

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
