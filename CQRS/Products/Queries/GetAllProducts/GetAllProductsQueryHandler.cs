using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Queries.GetAllProducts;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQueryRequest, List<ProductDto>>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetAllProductsQueryHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<ProductDto>> Handle(GetAllProductsQueryRequest request, CancellationToken cancellationToken)
    {
        var products = await _context.Products.ToListAsync(cancellationToken);
        return _mapper.Map<List<ProductDto>>(products);
    }
}
