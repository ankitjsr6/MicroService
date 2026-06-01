using BuildingBlock.CQRS;
using CatalogAPI.Models;
using MediatR;
using System.Windows.Input;

namespace CatalogAPI.Products.CreateProduct
{
    //  command to create the object
    public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price):ICommand<CreateProductResult>;
    //  return of the command object
    public record CreateProductResult(Guid Id);
    public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            //  Business Logic to create a product
            var product = new Product()
            {
                Name=request.Name,
                Category=request.Category
            };

            return new CreateProductResult(Guid.NewGuid());
        }
    }
}
