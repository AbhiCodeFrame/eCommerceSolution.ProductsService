
using DataAccessLayer.Entities;
using eCommerce.BusinessLogicLayer.DTO;
using System.Linq.Expressions;

namespace eCommerce.BusinessLogicLayer.ServiceContracts
{
    public interface IProductsService
    {
        /// <summary>
        /// fetxh all the products from the database and return them as a list of ProductResponse objects
        /// </summary>
        /// <returns>Returns all the products</returns>
        Task<List<ProductResponse?>> GetProducts();

        /// <summary>
        /// get the product from the database based on the provided productID and return it as a ProductResponse object
        /// </summary>
        /// <param name="conditionExpression"></param>
        /// <returns>Returns the product or null</returns>

        Task<List<ProductResponse?>> GetProductsbyCondition(Expression<Func<Product, bool>> conditionExpression);

        /// <summary>
        /// returns a single product from the database based on the provided condition expression and return it as a ProductResponse object. If no product matches the condition, it returns null.
        /// </summary>
        /// <param name="conditionExpression"></param>
        /// <returns>Returns the product if exist</returns>
        Task<ProductResponse?> GetProductbyCondition(Expression<Func<Product, bool>> conditionExpression);
        Task<ProductResponse?> AddProduct(ProductAddRequest productRequest);
        Task<ProductResponse?> UpdateProduct(ProductUpdateRequest productRequest);
        Task<bool?> DeleteProduct(Guid productID);
    }
}
