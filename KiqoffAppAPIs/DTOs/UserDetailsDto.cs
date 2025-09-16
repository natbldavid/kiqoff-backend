using System.Collections.Generic;

namespace KiqoffAppAPIs.DTOs
{
    public class UserDetailsDto : UsersDto
    {
        public List<TeamMembershipDto> TeamMemberships { get; set; } = new();
        public List<TeamRoleDto> TeamRoles { get; set; } = new();
    }
}