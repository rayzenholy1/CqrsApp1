using MediatR;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Commands.CreateProduct;

public record CreateProductCommandRequest(CreateProductDto Dto) : IRequest<ProductDto>;
