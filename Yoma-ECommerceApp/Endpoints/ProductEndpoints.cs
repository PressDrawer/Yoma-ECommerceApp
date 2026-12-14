using MediatR;
using Yoma_ECommerce.Application.Features.Products.Commands.CreateProduct;
using Yoma_ECommerce.Application.Features.Products.Commands.DeleteProduct;
using Yoma_ECommerce.Application.Features.Products.Commands.UpdateProduct;
using Yoma_ECommerce.Application.Features.Products.Queries.GetAllProducts;
using Yoma_ECommerce.Application.Features.Products.Queries.GetProductById;

namespace Yoma_ECommerceApp.Endpoints
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products").WithTags("Products");

            group.MapGet("/", GetAll);
            group.MapGet("/{id:guid}", GetById);
            group.MapPost("/", Create);
            group.MapPut("/{id:guid}", Update);
            group.MapDelete("/{id:guid}", Delete);

            return app;
        }

        private static async Task<IResult> GetAll(ISender sender, CancellationToken cancellationToken)
        {
            var products = await sender.Send(new GetAllProductsQuery(), cancellationToken);
            return Results.Ok(products);
        }

        private static async Task<IResult> GetById(Guid id, ISender sender, CancellationToken cancellationToken)
        {
            var product = await sender.Send(new GetProductByIdQuery(id), cancellationToken);
            return Results.Ok(product);
        }

        private static async Task<IResult> Create(CreateProductCommand command, ISender sender, CancellationToken cancellationToken)
        {
            var product = await sender.Send(command, cancellationToken);
            return Results.Created($"/api/products/{product.Id}", product);
        }

        private static async Task<IResult> Update(Guid id, UpdateProductCommand command, ISender sender, CancellationToken cancellationToken)
        {
            if (id != command.Id)
            {
                return Results.BadRequest("Route id does not match the command id.");
            }

            var product = await sender.Send(command, cancellationToken);
            return Results.Ok(product);
        }

        private static async Task<IResult> Delete(Guid id, ISender sender, CancellationToken cancellationToken)
        {
            await sender.Send(new DeleteProductCommand(id), cancellationToken);
            return Results.NoContent();
        }
    }
}
