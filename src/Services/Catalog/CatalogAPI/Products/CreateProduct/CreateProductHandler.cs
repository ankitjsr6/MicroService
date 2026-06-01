using BuildingBlock.CQRS;
using MediatR;
using System.Windows.Input;

namespace CatalogAPI.Products.CreateProduct
{
    //  command to create the object
    public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price):ICommand<CreateProductResult>;
    //  return of the command object
    public record CreateProductResult(Guid Id);
    public class CreateProductCommandHandler
    {

    }
}
