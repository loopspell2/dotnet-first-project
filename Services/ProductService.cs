
public interface IProductService
{
    List<string> GetProducts();
}

public class ProductService : IProductService
{
    public List<string> GetProducts()
    {
        return new() { "Laptop", "Phone", "Tablet" };
    }
}

