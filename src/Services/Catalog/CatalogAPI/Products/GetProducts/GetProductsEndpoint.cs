using BuildingBlock.CQRS;
using Carter;
using CatalogAPI.Models;
using CatalogAPI.Products.CreateProduct;
using Mapster;
using MediatR;

namespace CatalogAPI.Products.GetProducts
{
    public record GetProductRequest(int? PageNumner=1,int? PageSize=10);
    public record GetProductsResponse(IEnumerable<Product> Products);
    public class GetProductsEndpoint : ICarterModule
    {
        void ICarterModule.AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products", async (ISender sender) => 
            {
                var result = await sender.Send(new GetProductsQuery());
                var reponse = result.Adapt<GetProductsResponse>();
                return Results.Ok(reponse);
            })
            .WithName("GetProducts")
            .Produces<GetProductsResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithDescription("Get Products");

        }
    }
}
