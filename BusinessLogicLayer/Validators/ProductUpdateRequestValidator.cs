using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eCommerce.BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{

    public ProductUpdateRequestValidator()
    {
        //Product ID
        RuleFor(x => x.ProductID).NotEmpty().WithMessage("Product name is required.");
       
        //Product Name
        RuleFor(x => x.ProductName)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(100).WithMessage("Product name must not exceed 100 characters.");

        //Category is enum
        RuleFor(x => x.Category)
            .IsInEnum().WithMessage("Category Name cann't be blank");

        //Unnit Price
        RuleFor(x => x.UnitPrice)
            .GreaterThan(0).WithMessage("Unit price must be greater than zero.");
        RuleFor(x => x.QuantityInStock)
            .GreaterThanOrEqualTo(0).WithMessage("Quantity in stock cannot be negative.");


        //Quntity in stock

        RuleFor(x => x.QuantityInStock)
            .InclusiveBetween(0, int.MaxValue).WithMessage("Quantity in stock should between 0 to " + int.MaxValue);

    }
}
