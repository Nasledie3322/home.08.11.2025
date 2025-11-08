namespace WebApplication1.Infastructure;
using Entity;
public interface IProductService
{
    public string UpdateProduct(int id, string a, decimal b);
        public List<Product> GetProducts();

    public string DeleteProduct(int id);
        public string AddProduct(Product product);

}