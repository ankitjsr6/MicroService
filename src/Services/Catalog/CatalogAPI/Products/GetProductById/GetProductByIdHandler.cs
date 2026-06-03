using BuildingBlock.CQRS;
using CatalogAPI.Exceptions;
using CatalogAPI.Models;
using Marten;
using Marten.Linq.QueryHandlers;

namespace CatalogAPI.Products.GetProductById
{
    public record GetProductByIdQuery(Guid Id):IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(Product Product);
    public class GetProductByIdQueryHandler(IDocumentSession   session, ILogger<GetProductByIdQueryHandler> logger ):IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductByIdQueryHandler with query @{query}",query);
            var product = await session.LoadAsync<Product>(query.Id, cancellationToken);

            if (product is null)
            {
                throw new ProductNotFoundException();
            }

            return new GetProductByIdResult(product);

        }
    }
}
