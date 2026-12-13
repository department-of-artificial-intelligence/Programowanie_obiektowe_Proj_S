using Project.Services.Abstractions.Products;

namespace Project.Services.Implementations.Products;

public abstract class ProductService : IProductService
{
    public void ValidateProduct(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Nazwa produktu jest wymagana.", nameof(productName));
    }
}
