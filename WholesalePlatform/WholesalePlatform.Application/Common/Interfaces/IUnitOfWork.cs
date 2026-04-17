using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Application.Common.Interfaces
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        string? Email { get; }
        string? UserType { get; }
    }

    public interface IUnitOfWork : IDisposable
    {
        IRepository<T> Repository<T>() where T : BaseEntity;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id);
        IQueryable<T> GetAll();
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity); // Soft delete внутри
    }

    public interface IEmailSender
    {
        Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default);
    }

    public interface IPasswordService
    {
        string HashPassword(string password);
        bool VerifyHashedPassword(string passwordHash, string providedPassword);
        string GenerateRandomPassword(int length = 14);
    }

    public interface IJwtTokenService
    {
        string GenerateToken(Guid userId, string email, string userType, IEnumerable<string> permissions);
    }
}
