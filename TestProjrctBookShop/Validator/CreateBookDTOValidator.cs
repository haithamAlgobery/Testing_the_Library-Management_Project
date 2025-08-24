using FluentValidation;
using TestProjrctBookShop.FolderDto;

namespace TestProjrctBookShop.Validator
{
    public class CreateBookDTOValidator : AbstractValidator<ModelCreateNewBookDTO>
    {
        public CreateBookDTOValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Book title is required.")
                .Length(2, 150).WithMessage("Title must be between 2 and 150 characters.");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Author name is required.")
                .Length(2, 100).WithMessage("Author name must be between 2 and 100 characters.")
                .Matches(@"^[a-zA-Z\s]+$").WithMessage("Author name must contain only letters and spaces.");

            RuleFor(x => x.Year)
                .InclusiveBetween(1450, DateTime.Now.Year)
                .WithMessage($"Publication year must be between 1450 and {DateTime.Now.Year}.");
        }

    }
}
