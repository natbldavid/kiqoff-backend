namespace KiqoffAppAPIs.DTOs
{
    public class TeamRoleCreateDto
    {
        public int TeamId { get; set; }
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public int? GrantedBy { get; set; }   // optional
    }
}
