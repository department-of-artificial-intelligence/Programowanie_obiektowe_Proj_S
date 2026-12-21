
using Project.Model.Interfaces;

namespace Project.Model.Entities
{
    public sealed class User : IUser
    {
        public Guid UserId { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; }
        public string Email { get; private set; }
        public bool IsActive { get; private set; } = true;

        private string PasswordHash { get; set; } = string.Empty;

        public Wallet Wallet { get; private set; } = null!;

        IWallet IUser.Wallet => Wallet;

        public User(
            string name,
            string email,
            string passwordHash,
            Wallet wallet)
        {
            ValidateProfile(name, email);

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required.");

            Name = name;
            Email = email;
            PasswordHash = passwordHash;

            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Wallet.AssignToUser(UserId);
        }

        private User()
        {
            Name = string.Empty;
            Email = string.Empty;
        }

        public void UpdateProfile(string name, string email)
        {
            ValidateProfile(name, email);
            Name = name;
            Email = email;
        }

        // Inactive users keep their history but cannot start new charging sessions.
        public void Deactivate() => IsActive = false;

        public void Activate() => IsActive = true;

        private static void ValidateProfile(string name, string email)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (!email.Contains('@'))
                throw new ArgumentException("Invalid email.");
        }
    }
}

