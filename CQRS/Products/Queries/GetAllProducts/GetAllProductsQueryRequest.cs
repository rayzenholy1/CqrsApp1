using MediatR;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Queries.GetAllProducts;

public record GetAllProductsQueryRequest : IRequest<List<ProductDto>>;
