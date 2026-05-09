using DataAccessLayer.Context;
using DataAccessLayer.Entities;
using eCommerce.DataAccessLayer.RepositoryContracts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Repositories;

public class ProductRepository : IProductsRepository
{

    private readonly ApplicationDbContext _dbContext;

    public ProductRepository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<Product?> AddProduct(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();
        return product;
    }

     public async Task<bool?> DeleteProduct(Guid productID)
    {
        Product? existingProduct = _dbContext.Products.FirstOrDefault(temp => temp.ProductID == productID);

        if (existingProduct == null)
        {
            return false;
        }

        _dbContext.Products.Remove(existingProduct);
        int affectedrowcount = await _dbContext.SaveChangesAsync();
        return affectedrowcount > 0;
    }
    
    public async Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Product>> GetProducts()
    {
        return await _dbContext.Products.ToListAsync();
    }

    public async Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression)
    {
        return await _dbContext.Products.Where(conditionExpression).ToListAsync();
    }
    public async Task<Product?> UpdateProduct(Product product)
    {
        Product? existingProduct = _dbContext.Products.Where(temp => temp.ProductID == product.ProductID).FirstOrDefault();

        if (existingProduct == null)
        {
            return null;
        }

        existingProduct.ProductName = product.ProductName;
        existingProduct.UnitPrice = product.UnitPrice;
        existingProduct.Category = product.Category;
        existingProduct.QuantityInStock = product.QuantityInStock;

        await _dbContext.SaveChangesAsync();

        return existingProduct;
    }
}
