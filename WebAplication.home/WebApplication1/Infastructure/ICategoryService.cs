using WebApplication1.Entity;

namespace WebApplication1.Infastructure;

public interface ICategoryService
{
    public string AddCategory(Category category);
    public List<Category> GetCategories();
           public string DeleteCategory(int id);
    public string UpdateCategory(Category category);
}