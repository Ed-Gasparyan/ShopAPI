using FluentValidation;
using ShopAPI.Application.Validators.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopAPI.Application.Validators.GenericValidator
{
    public class ProductValidator<T> : AbstractValidator<T> where T : IProductInput
    {
        public ProductValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Product name is required")
                .MaximumLength(100);

            RuleFor(p => p.Description)
                .MaximumLength(500);

            RuleFor(p => p.Price)
                .GreaterThan(0);

            RuleFor(p => p.Stock)
                .GreaterThan(0);

            RuleFor(p => p.CategoryIds)
                .NotNull()
                .Must(c => c.Count >= 2 && c.Count <= 3)
                    .WithMessage("A product must belong to 2 or 3 categories")
                .Must(c => c.Distinct().Count() == c.Count)
                    .WithMessage("Category IDs must be unique");
        }
    }
}
