using MediatR;
using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Application.DTOs;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Products;

public record GetProductsQuery : IRequest<IReadOnlyList<ProductDto>>;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, IReadOnlyList<ProductDto>>
{
    private readonly IUnitOfWork _uow;
    public GetProductsHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<IReadOnlyList<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        return await _uow.Repository<Product>()
            .GetAll()
            .OrderBy(p => p.Name)
            .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.StockQuantity))
            .ToListAsync(cancellationToken);
    }
}

