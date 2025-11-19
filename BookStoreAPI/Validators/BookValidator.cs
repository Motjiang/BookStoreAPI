using BookStoreAPI.Models;
using FluentValidation;

namespace BookStoreAPI.Validators
{
    public class BookValidator : AbstractValidator<Book>
    {
        public BookValidator()
        {
            RuleFor(b => b.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(100).WithMessage("Title must be less than 100 characters");

            RuleFor(b => b.Author)
                .NotEmpty().WithMessage("Author is required")
                .MaximumLength(50).WithMessage("Author must be less than 50 characters");

            RuleFor(b => b.Price)
                .GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }
}
