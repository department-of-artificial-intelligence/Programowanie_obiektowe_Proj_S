namespace Services.DTO.Users
{
    public class UserDto
    {
        public int Id { get; private set; }
        public string Username { get; private set; }
        public string FirstName { get; private set; }
        public bool IsReviewer { get; private set; }
        public bool IsAdmin { get; private set; }

        public UserDto(int id, string username, string firstName, bool isReviewer, bool isAdmin)
        {
            Id = id;
            Username = username;
            FirstName = firstName;
            IsReviewer = isReviewer;
            IsAdmin = isAdmin;
        }
    }
}
