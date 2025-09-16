namespace KiqoffAppAPIs.DTOs
{
    public class UsersDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DisplayPhotoUrl { get; set; }
        public bool IsActive { get; set; }
    }

}
