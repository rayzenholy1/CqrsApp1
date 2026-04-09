using MediatR;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Queries.GetProductById;

public record GetProductByIdQueryRequest(int Id) : IRequest<ProductDto?>;
