using MediatR;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Products;

public record UpdateProductCommand(Guid Id, string Name, decimal Price, int StockQuantity) : IRequest;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand>
{
    private readonly IUnitOfWork _uow;
    public UpdateProductHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _uow.Repository<Product>().GetByIdAsync(request.Id);
        if (product is null) throw new KeyNotFoundException("Product not found");

        product.Name = request.Name.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        _uow.Repository<Product>().Update(product);

        await _uow.SaveChangesAsync(cancellationToken);
    }
}

