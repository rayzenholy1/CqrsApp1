using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CqrsApp.Data;
using CqrsApp.Models;

namespace CqrsApp.CQRS.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommandRequest, ProductDto?>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ProductDto?> Handle(UpdateProductCommandRequest request, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product is null)
            return null;

        _mapper.Map(request.Dto, product);
        await _context.SaveChangesAsync(cancellationToken);
        return _mapper.Map<ProductDto>(product);
    }
}
