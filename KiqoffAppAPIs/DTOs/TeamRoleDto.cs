using System;

namespace KiqoffAppAPIs.DTOs
{
    public class TeamRoleDto
    {
        public int Id { get; set; }

        public int TeamId { get; set; }
        public TeamLookupDto Team { get; set; }

        public int RoleId { get; set; }
        public RoleLookupDto Role { get; set; }

        public int? GrantedByUserId { get; set; }
        public string GrantedByFullName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
