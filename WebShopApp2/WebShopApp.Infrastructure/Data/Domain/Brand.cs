using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Brand
{
    public int Id { get; set; }
    
    public string BrandName { get; set; } = null!;

    public virtual IEnumerable<Product> Products { get; set; } = new List<Product>();
}
