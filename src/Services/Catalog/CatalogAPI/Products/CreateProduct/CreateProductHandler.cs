using BuildingBlock.CQRS;
using CatalogAPI.Models;
using FluentValidation;
using Marten;
using MediatR;
using System.Windows.Input;

namespace CatalogAPI.Products.CreateProduct
{
    //  command to create the object
    public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price):ICommand<CreateProductResult>;

    //  return of the command object
    public record CreateProductResult(Guid Id);

    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        }
    }

    public class CreateProductCommandHandler(IDocumentSession session, IValidator<CreateProductCommand> validator) : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var result = await validator.ValidateAsync(request,cancellationToken);
            var errors = result.Errors.Select(x=>x.ErrorMessage).ToList();
            if (errors.Any())
            {
                throw new ValidationException(errors.FirstOrDefault());
            }

            //  Business Logic to create a product
            var product = new Product()
            {
                Name=request.Name,
                Category=request.Category,
                Description=request.Description,
                ImageFile   =request.ImageFile,
                Price=request.Price
            };
            //  save to store, which will save to database
            session.Store(product);
            await session.SaveChangesAsync(cancellationToken);

            return new CreateProductResult(product.Id);
        }
    }
}
