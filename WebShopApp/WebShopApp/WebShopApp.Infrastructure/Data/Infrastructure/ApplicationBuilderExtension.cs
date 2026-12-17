using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using WebShopApp.Infrastructure.Data;
using WebShopApp.Infrastructure.Data.Domain;

static async Task RoleSeeder(IServiceProvider services)
{
    throw new NotImplementedException();
}

static async Task SeedAdministrator(IServiceProvider services)
{
    throw new NotImplementedException();
}

 static void SeedCategories(ApplicationDbContext dataCategory)
{
    if (dataCategory.Categories.Any())
    {
        return;
    }
    dataCategory.Categories.AddRange(new[]
    {
        new Category {CategoryName="Laptop"},
        new Category {CategoryName="Computer"},
        new Category {CategoryName="Monitor"},
        new Category {CategoryName="Accessory"},
        new Category {CategoryName="TV"},
        new Category {CategoryName="Mobile phone"},
        new Category {CategoryName="Smart watch"}
    });
    dataCategory.SaveChanges();
}
 static void SeedBrands(ApplicationDbContext dataBrand)
{
    if (dataBrand.Brands.Any())
    {
        return;
    }
    dataBrand.Brands.AddRange(new[]
    {
        new Brand {BrandName="Acer"},
        new Brand {BrandName="Asus"},
        new Brand {BrandName="Apple"},
        new Brand {BrandName="Dell"},
        new Brand {BrandName="HP"},
        new Brand {BrandName="Huawei"},
        new Brand {BrandName="Lenovo"},
        new Brand {BrandName="Samsung"},
    });
    dataBrand.SaveChanges();
}

