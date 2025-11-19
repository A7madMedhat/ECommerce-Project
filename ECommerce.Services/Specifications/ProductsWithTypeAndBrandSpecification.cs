using ECommerce.Domain.Entities.ProductModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Services.Specifications
{
    internal class ProductsWithTypeAndBrandSpecification : BaseSpecifications<Product, int>
    {
        // Ctor To Get Product By Id
        public ProductsWithTypeAndBrandSpecification(int id) : base(P=>P.Id == id)
        {
            AddInclude(P => P.ProductType);
            AddInclude(P => P.ProductBrand);
        }

        // Ctor To Get All Products
        public ProductsWithTypeAndBrandSpecification() : base(null!)
        {
            AddInclude(P => P.ProductType);
            AddInclude(P => P.ProductBrand);
        }
    }
}
