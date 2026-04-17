using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace WholesalePlatform.Tests.Helpers;

/// <summary>
/// Обёртка над IQueryable, которая реализует IAsyncEnumerable и EF Core IAsyncQueryProvider,
/// необходимые для методов ToListAsync, FirstOrDefaultAsync, AnyAsync и т.д. в юнит-тестах.
/// </summary>
internal class AsyncQueryable<T> : IQueryable<T>, IAsyncEnumerable<T>
{
    private readonly IQueryable<T> _inner;

    public AsyncQueryable(IEnumerable<T> data)
    {
        var q = data.AsQueryable();
        Provider = new AsyncQueryProvider<T>(q.Provider);
        Expression = q.Expression;
        _inner = q;
    }

    // Используется при CreateQuery внутри провайдера
    internal AsyncQueryable(IQueryable<T> inner, IQueryProvider provider)
    {
        _inner = inner;
        Provider = provider;
        Expression = inner.Expression;
    }

    public Type ElementType => typeof(T);
    public Expression Expression { get; }
    public IQueryProvider Provider { get; }

    public IEnumerator<T> GetEnumerator() => _inner.GetEnumerator();
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => _inner.GetEnumerator();

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        => new AsyncEnumerator<T>(_inner.GetEnumerator());
}

internal class AsyncEnumerator<T> : IAsyncEnumerator<T>
{
    private readonly IEnumerator<T> _inner;
    public AsyncEnumerator(IEnumerator<T> inner) => _inner = inner;
    public T Current => _inner.Current;
    public ValueTask<bool> MoveNextAsync() => ValueTask.FromResult(_inner.MoveNext());
    public ValueTask DisposeAsync() { _inner.Dispose(); return ValueTask.CompletedTask; }
}

/// <summary>
/// Реализует EF Core IAsyncQueryProvider поверх обычного LINQ-провайдера.
/// </summary>
internal class AsyncQueryProvider<T> : IAsyncQueryProvider
{
    private readonly IQueryProvider _inner;
    public AsyncQueryProvider(IQueryProvider inner) => _inner = inner;

    public IQueryable CreateQuery(Expression expression) => _inner.CreateQuery(expression);

    public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
    {
        var q = _inner.CreateQuery<TElement>(expression);
        return new AsyncQueryable<TElement>(q, new AsyncQueryProvider<TElement>(_inner));
    }

    public object? Execute(Expression expression) => _inner.Execute(expression);
    public TResult Execute<TResult>(Expression expression) => _inner.Execute<TResult>(expression);

    // EF Core вызывает этот метод для FirstOrDefaultAsync, AnyAsync, CountAsync и т.д.
    public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
    {
        // TResult обычно Task<T> или ValueTask<T>
        var resultType = typeof(TResult);

        if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Task<>))
        {
            var innerType = resultType.GetGenericArguments()[0];
            var syncResult = _inner.Execute(expression);
            // Конвертируем в Task<innerType>
            var fromResult = typeof(Task).GetMethod(nameof(Task.FromResult))!
                .MakeGenericMethod(innerType)
                .Invoke(null, new[] { syncResult });
            return (TResult)fromResult!;
        }

        return _inner.Execute<TResult>(expression);
    }
}
