
namespace Project.DTO.Extensions
{
    using Project.DTO.User;
    using Project.Model.Entities;

    public static class UserMappingExtensions
    {
        // The password is hashed by the application layer, so the already
        // computed hash is passed in here instead of being read from the DTO.
        public static User ToEntity(
            this CreateUserDto dto,
            string passwordHash)
        {
            ArgumentNullException.ThrowIfNull(dto);

            return new User(
                dto.Name,
                dto.Email,
                passwordHash,
                new Wallet());
        }

        public static UserDto ToDto(this User user)
        {
            ArgumentNullException.ThrowIfNull(user);

            return new UserDto
            {
                UserId = user.UserId,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive
            };
        }

        public static void UpdateFromDto(
            this User user,
            UpdateUserDto dto)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(dto);

            if (user.UserId != dto.UserId)
                throw new ArgumentException("The user ID in the DTO does not match the entity.");

            user.UpdateProfile(
                dto.Name,
                dto.Email);
        }
    }
}
