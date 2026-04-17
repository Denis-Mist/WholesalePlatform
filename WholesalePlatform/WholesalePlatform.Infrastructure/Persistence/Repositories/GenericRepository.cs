using Microsoft.EntityFrameworkCore;
using WholesalePlatform.Application.Common.Interfaces;
using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Infrastructure.Persistence.Repositories;


public class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly ApplicationDbContext _context;
    public GenericRepository(ApplicationDbContext context) => _context = context;

    public async Task<T?> GetByIdAsync(Guid id) => await _context.Set<T>().FindAsync(id);

    public IQueryable<T> GetAll() => _context.Set<T>().AsNoTracking();

    public void Add(T entity) => _context.Set<T>().Add(entity);

    public void Update(T entity) => _context.Set<T>().Update(entity);

    public void Delete(T entity) => _context.Set<T>().Remove(entity); // Сработает логика в SaveChanges
}