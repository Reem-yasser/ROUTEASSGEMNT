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
    public class DataSeeding(StoreDbContext _storeDbContext) : IDataSeeding
    {

        public void DataSeed()
        {
            try
            {
                if (_storeDbContext.Database.GetPendingMigrations().Any())
                {
                    _storeDbContext.Database.Migrate();
                }

                if (!_storeDbContext.productBrands.Any())
                {
                    var productBrandsData = File.ReadAllText(@"..\Infrastructure\PresistenceLayer\Data\DataSeed\brands.json");

                    // convert String to c# object 

                    var brands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData);

                    if (brands is not null && brands.Any())
                    {
                        _storeDbContext.productBrands.AddRange(brands);

                    }

                }
                if (!_storeDbContext.productTypes.Any())
                {

                    var productTypesData = File.ReadAllText(@"..\Infrastructure\PresistenceLayer\Data\DataSeed\types.json");
                    // convert String to c# object 

                    var types = JsonSerializer.Deserialize<List<ProductType>>(productTypesData);

                    if (types is not null && types.Any())
                    {
                        _storeDbContext.productTypes.AddRange(types);

                    }

                }
                if (!_storeDbContext.products.Any())
                {

                    var productsData = File.ReadAllText(@"..\Infrastructure\PresistenceLayer\Data\DataSeed\products.json");
                    // convert String to c# object 

                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);

                    if (products is not null && products.Any())
                    {
                        _storeDbContext.products.AddRange(products);

                    }

                }

                _storeDbContext.SaveChanges();
            }
            catch(Exception)
            {
                //to do 
            }


        }
    }
}
