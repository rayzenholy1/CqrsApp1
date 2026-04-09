using MediatR;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Commands.UpdateProduct;

public record UpdateProductCommandRequest(int Id, UpdateProductDto Dto) : IRequest<ProductDto?>;
