using MediatR;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Products;

public record CreateProductCommand(string Name, decimal Price, int StockQuantity) : IRequest<Guid>;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    public CreateProductHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Price = request.Price,
            StockQuantity = request.StockQuantity
        };

        _unitOfWork.Repository<Product>().Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}