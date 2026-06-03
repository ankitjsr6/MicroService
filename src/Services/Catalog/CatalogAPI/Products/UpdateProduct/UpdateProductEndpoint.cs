using Carter;
using MediatR;

namespace CatalogAPI.Products.UpdateProduct
{
    //  public record UpdateProductResult(bool IsSuccess);
    public record UpdateProductRequest(Guid Id, string Name, List<string> Category, string Description, string ImageFile, decimal Price);
    public record UpdateProductResponse(bool IsSuccess);
    public class UpdateProductEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPut("/products/", async (UpdateProductRequest request, ISender sender) => 
            {


            });
        }
    }
}
