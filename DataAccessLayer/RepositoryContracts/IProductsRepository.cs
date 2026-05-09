using DataAccessLayer.Entities;
using System.Linq.Expressions;

namespace eCommerce.DataAccessLayer.RepositoryContracts;

/// <summary>
/// Represent a repository for mananging 'products' table    
/// </summary>
public interface IProductsRepository
{
    Task<IEnumerable<Product>> GetProducts();
    /// <summary>
    /// Retrive all the product based on specific condition asyncronosly
    /// </summary>
    Task<IEnumerable<Product?>> GetProductsByCondition(Expression<Func<Product, bool>> conditionExpression);
    /// <summary>
    /// This condition filter product or null if not found
    /// </summary>
    /// <param name="conditionExpression"></param>
    /// <returns>Returnes single product or null if not found</returns>      
    Task<Product?> GetProductByCondition(Expression<Func<Product, bool>> conditionExpression);

    /// <summary>
    /// adding product 
    /// </summary>
    /// <param name="product"></param>
    /// <returns>product can be added or not</returns>
    Task<Product?> AddProduct(Product product);

    /// <summary>
    ///  product can be updated on not
    /// </summary>
    /// <param name="product"></param>
    /// <returns></returns>
    Task<Product?> UpdateProduct(Product product);

    /// <summary>
    /// delete product 
    /// </summary>
    /// <param name="productID"></param>
    /// <returns></returns>
    Task<bool?> DeleteProduct(Guid productID);
}
