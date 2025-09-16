namespace KiqoffAppAPIs.DTOs
{
    public class AuthUserCreateDto
    {
        public int UserId { get; set; } // The ID of the user being created or updating password
        public string Password { get; set; } = null!;
    }
}
