using WebShopApp.Infrastructure.Data.Domain;

namespace WebShopApp.Contracts;
public interface ICategoryService
{
    List<Category> GetCategories();
    Category GetCategoryById(int categoryId);
    List<Product> GetProductsByCategory(int categoryId);
}
