using DomainLayer.Contracts;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using PresistenceLayer.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PresistenceLayer
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _storeDbContext;
        public DataSeeding(StoreDbContext storeDbContext)
        {
            _storeDbContext = storeDbContext; 
        }

        public async Task DataSeedAsync()
        {
            try
            {
                if ((await _storeDbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                   await _storeDbContext.Database.MigrateAsync();
                }

                if (!_storeDbContext.productBrands.Any())
                {
                    //var productBrandsData = await File.ReadAllTextAsync(@"../Infrastructure/PresistenceLayer/Data/DataSeed/brands.json");
                    var productBrandsData = File.OpenRead(@"../Infrastructure/PresistenceLayer/Data/DataSeed/brands.json");

                    // convert String to c# object 

                    var brands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(productBrandsData);

                    if (brands is not null && brands.Any())
                    {
                       await _storeDbContext.AddRangeAsync(brands);
                    }
                }

                if (!_storeDbContext.productTypes.Any())
                {

                    var productTypesData = File.OpenRead(@"../Infrastructure/PresistenceLayer/Data/DataSeed/types.json");
                    // convert String to c# object 

                    var types = await JsonSerializer.DeserializeAsync<List<ProductType>>(productTypesData);

                    if (types is not null && types.Any())
                    {
                       await _storeDbContext.AddRangeAsync(types);

                    }

                }
                if (!_storeDbContext.products.Any())
                {

                    var productsData = File.OpenRead(@"..\Infrastructure\PresistenceLayer\Data\DataSeed\products.json");
                    // convert String to c# object 

                    var products = await JsonSerializer.DeserializeAsync<List<Product>>(productsData);

                    if (products is not null && products.Any())
                    {
                       await _storeDbContext.AddRangeAsync(products);

                    }

                }

                await _storeDbContext.SaveChangesAsync();
            }
            catch(Exception)
            {
                //to do 
            }


        }
    }
}
