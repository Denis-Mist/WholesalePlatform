using MediatR;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Entities;

namespace WholesalePlatform.Application.Features.Products;

public record DeleteProductCommand(Guid Id) : IRequest;

public class DeleteProductHandler : IRequestHandler<DeleteProductCommand>
{
    private readonly IUnitOfWork _uow;
    public DeleteProductHandler(IUnitOfWork uow) => _uow = uow;

    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _uow.Repository<Product>().GetByIdAsync(request.Id);
        if (product is null) throw new KeyNotFoundException("Product not found");

        _uow.Repository<Product>().Delete(product);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}

