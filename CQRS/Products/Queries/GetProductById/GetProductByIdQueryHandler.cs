using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQueryRequest, ProductDto?>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetProductByIdQueryHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQueryRequest request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        return product is null ? null : _mapper.Map<ProductDto>(product);
    }
}
