using Moq;
using System.Linq.Expressions;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Tests.Helpers;

/// <summary>
/// Хелпер для создания мок-репозиториев с in-memory данными.
/// </summary>
public static class MockRepositoryHelper
{
    /// <summary>
    /// Создаёт мок IRepository<T> с заданным набором данных.
    /// GetAll() возвращает IQueryable по списку, GetByIdAsync ищет по Id.
    /// </summary>
    public static Mock<IRepository<T>> Create<T>(IList<T>? data = null) where T : BaseEntity
    {
        var list = data ?? new List<T>();
        var mock = new Mock<IRepository<T>>();

        mock.Setup(r => r.GetAll()).Returns(() => new AsyncQueryable<T>(list));
        mock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Guid id) => list.FirstOrDefault(e => e.Id == id));
        mock.Setup(r => r.Add(It.IsAny<T>())).Callback<T>(e => list.Add(e));
        mock.Setup(r => r.Update(It.IsAny<T>()));
        mock.Setup(r => r.Delete(It.IsAny<T>())).Callback<T>(e => list.Remove(e));

        return mock;
    }
}
