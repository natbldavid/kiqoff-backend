using System;

namespace KiqoffAppAPIs.DTOs
{
    public class TeamMembershipUpsertDto
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public int PrimaryPositionId { get; set; }
        public DateOnly JoinedAt { get; set; }   // DateOnly
        public DateOnly? LeftAt { get; set; }    // DateOnly?
        public bool IsActive { get; set; } = true;
    }
}
