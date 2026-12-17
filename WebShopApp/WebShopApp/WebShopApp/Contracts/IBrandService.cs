using WebShopApp.Infrastructure.Data.Domain;

namespace WebShopApp.Contracts;
public interface IBrandService
{
    List<Brand> GetBrands();
    Brand GetBrandById(int brandId);
    List<Product> GetProductsByBrand(int brandId);
}
