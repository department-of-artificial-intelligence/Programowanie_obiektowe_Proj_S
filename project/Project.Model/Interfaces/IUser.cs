namespace Project.Model.Interfaces
{
    public interface IUser
    {
        Guid UserId { get; }
        string Name { get; }
        string Email { get; }
        bool IsActive { get; }
        IWallet Wallet { get; }

        void UpdateProfile(string name, string email);
    }
}
