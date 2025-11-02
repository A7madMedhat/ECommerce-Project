using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext dbContext;

        public DataInitializer(StoreDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public void Initialize()
        {
            try
            {
                var HasProducts = dbContext.Products.Any();
                var HasBrands = dbContext.ProductBrands.Any();
                var HasTypes = dbContext.ProductTypes.Any();

                if (HasProducts && HasBrands && HasTypes) return;

                // Brands + Types First Then Products
                if(!HasBrands)
                {
                    SeedDataFromJson<ProductBrand,int>("brands.json",dbContext.ProductBrands);
                }
                if(!HasTypes)5
                {
                    SeedDataFromJson<ProductType,int>("types.json",dbContext.ProductTypes);
                }

                dbContext.SaveChanges();

                if (!HasProducts)
                {
                    SeedDataFromJson<Product,int>("products.json",dbContext.Products);
                }

                dbContext.SaveChanges();

            }
            catch(Exception ex)
            {
                Console.WriteLine($"DataSeed Failed: {ex}");
                return;
            }

        }

        private void SeedDataFromJson<T,TKey>(string fileName , DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            // D:\Route_Aliaa_Tarek\Eng Aliaa Tarek\08 Web API\Project\ECommerce Solution\ECommerce.Persistence\Data\DataSeed\JSON Files\brands.json

            var FilePath = @"..\ECommerce Solution\ECommerce.Persistence\Data\DataSeed\JSONFiles\"+fileName;
            if(!File.Exists(FilePath)) throw new FileNotFoundException($"File {fileName} Is not Found");
            
            try
            {
                //var Data = File.ReadAllText(FilePath); // Will Read The Whole File Content As A String
                //// Will Take Along Time To Read The ALl Data

                using var DataStream = File.OpenRead(FilePath);

                var data = JsonSerializer.Deserialize<List<T>>(DataStream , new JsonSerializerOptions()
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (data is not null)
                {
                    dbset.AddRange(data);
                }

            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error While Reading Json File: {ex}");
                return;
            }

        }
    }
}
