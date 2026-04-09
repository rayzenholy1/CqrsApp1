using MediatR;

namespace CqrsApp.CQRS.Products.Commands.DeleteProduct;

public record DeleteProductCommandRequest(int Id) : IRequest<bool>;
