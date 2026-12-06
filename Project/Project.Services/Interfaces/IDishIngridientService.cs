namespace Project.Services.Interfaces
{
    public interface IDishIngridientService
    {
        Task ChangeQuantity(int dishIngridientId, decimal quintity);

        Task ChangeIngridient(int dishIngridientId, int ingridientId);
    }
}