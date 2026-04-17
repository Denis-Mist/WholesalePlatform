using Moq;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Tests.Helpers;

/// <summary>
/// Строитель мок-UnitOfWork. Позволяет зарегистрировать репозитории для нужных типов.
/// </summary>
public class UnitOfWorkBuilder
{
    private readonly Mock<IUnitOfWork> _mock = new();
    private readonly Dictionary<Type, object> _repos = new();

    public UnitOfWorkBuilder WithRepository<T>(Mock<IRepository<T>> repoMock) where T : BaseEntity
    {
        _repos[typeof(T)] = repoMock.Object;
        _mock.Setup(u => u.Repository<T>()).Returns(repoMock.Object);
        return this;
    }

    public UnitOfWorkBuilder WithSaveChanges(int result = 1)
    {
        _mock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
             .ReturnsAsync(result);
        return this;
    }

    public Mock<IUnitOfWork> Mock => _mock;
    public IUnitOfWork Build() => _mock.Object;
}
