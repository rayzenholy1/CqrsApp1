using AutoMapper;
using MediatR;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Commands.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommandRequest, ProductDto>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public CreateProductCommandHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto> Handle(CreateProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = _mapper.Map<Product>(request.Dto);
        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ProductDto>(product);
    }
}
