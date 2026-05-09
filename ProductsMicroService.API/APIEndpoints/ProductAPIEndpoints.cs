using eCommerce.BusinessLogicLayer.DTO;
using eCommerce.BusinessLogicLayer.ServiceContracts;
using eCommerce.BusinessLogicLayer.Validators;
using FluentValidation;
using FluentValidation.Results;

namespace eCommerce.ProductsMicroService.API.APIEndpoints;

public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        //GET /api/products
        app.MapGet("/api/products", async (IProductsService productsService) =>
        {
            List<ProductResponse?> products = await productsService.GetProducts();
            return Results.Ok(products);
        });


        //GET /api/products/search/product-id/00000000-0000-0000-0000-000000000000
        app.MapGet("/api/products/search/product-id/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
        {
            ProductResponse? product = await productsService.GetProductbyCondition(temp => temp.ProductID == ProductID);
            return Results.Ok(product);
        });


        //GET /api/products/search/xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
        app.MapGet("/api/products/search/{SearchString}", async (IProductsService productsService, string SearchString) =>
        {
            List<ProductResponse?> productsByProductName = await productsService.GetProductsbyCondition(temp => temp.ProductName != null && temp.ProductName.Contains(SearchString, StringComparison.OrdinalIgnoreCase));
            List<ProductResponse?> productsByCategory = await productsService.GetProductsbyCondition(temp => temp.Category != null && temp.Category.Contains(SearchString, StringComparison.OrdinalIgnoreCase));
            var products = productsByProductName.Union(productsByCategory).ToList();
            return Results.Ok(products);
        });


        //POST /api/products
        app.MapPost("/api/products", async (IProductsService productsService, IValidator<ProductAddRequest> productAddRequestValidator, ProductAddRequest productAddRequest) =>
        {
            ValidationResult validatonResult = await productAddRequestValidator.ValidateAsync(productAddRequest);

            //check if the validation failed

            if (!validatonResult.IsValid)
            {
                Dictionary<string, string[]> errors = validatonResult.Errors
                    .GroupBy(temp => temp.PropertyName)
                    .ToDictionary(temp => temp.Key, temp => temp.Select(t => t.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var addedProductResponse = await productsService.AddProduct(productAddRequest);

            if (addedProductResponse != null)
            {
                return Results.Created($"/api/products/search/product-id/{addedProductResponse}", addedProductResponse);
            }
            else
            {
                return Results.Problem("Error in Adding Product");
            }
        });

        //PUT /api/products
        app.MapPut("/api/products", async (IProductsService productsService, IValidator<ProductUpdateRequest> productUpdateRequestValidator, ProductUpdateRequest productUpdateRequest) =>
        {
            ValidationResult validatonResult = await productUpdateRequestValidator.ValidateAsync(productUpdateRequest);

            //check if the validation failed

            if (!validatonResult.IsValid)
            {
                Dictionary<string, string[]> errors = validatonResult.Errors
                    .GroupBy(temp => temp.PropertyName)
                    .ToDictionary(temp => temp.Key, temp => temp.Select(t => t.ErrorMessage).ToArray());

                return Results.ValidationProblem(errors);
            }

            var updatedProductResponse = await productsService.UpdateProduct(productUpdateRequest);

            if (updatedProductResponse != null)
            {
                return Results.Ok(updatedProductResponse);
            }
            else
            {
                return Results.Problem("Error in Updating Product");
            }
        });


        //DELETE /api/products
        app.MapDelete("/api/products/{ProductID:guid}", async (IProductsService productsService, Guid ProductID) =>
        {
            bool isDeleted = (bool)await productsService.DeleteProduct(ProductID);

            if (isDeleted)
            {
                return Results.Ok(isDeleted);
            }
            else
            {
                return Results.Problem("Error in Deleting Product");
            }
        });


        return app;
    }
}