using System;

namespace KiqoffAppAPIs.DTOs
{
    public class TeamMembershipDto
    {
        public int Id { get; set; }
        public int TeamId { get; set; }
        public TeamLookupDto Team { get; set; }

        public int PrimaryPositionId { get; set; }
        public PositionLookupDto PrimaryPosition { get; set; }

        public DateOnly JoinedAt { get; set; }   // DateOnly
        public DateOnly? LeftAt { get; set; }    // DateOnly?
        public bool IsActive { get; set; }
    }
}
