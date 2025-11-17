using FluentValidation;
using api.Application.DTOs;
using api.Application.Interfaces;

namespace api.Application.Validators
{
    public class CreateBookDtoValidator : AbstractValidator<CreateBookDto>
    {
        private readonly IBookRepository _bookRepository;

        public CreateBookDtoValidator(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
            
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .Length(1, 200).WithMessage("Title must be between 1 and 200 characters");
            
            // Author validation
            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Author is required")
                .Length(1, 100);
            
            // ISBN validation
            RuleFor(x => x.ISBN)
                .NotEmpty()
                .Matches(@"^\d{10}(\d{3})?$").WithMessage("ISBN must be 10 or 13 digits")
                .MustAsync(BeUniqueISBN).WithMessage("ISBN already exists");
        }

        private async Task<bool> BeUniqueISBN(string isbn, CancellationToken cancellation)
        {
            return !await _bookRepository.ISBNExistsAsync(isbn);
        }
    }
}
