using WholesalePlatform.Domain.Common;

namespace WholesalePlatform.Domain.Entities
{
    public class Permission : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // Например: "Products.Create"
    }

    public class UserPermission : BaseEntity
    {
        public Guid UserId { get; set; }
        public Guid PermissionId { get; set; }
        public User User { get; set; } = null!;
        public Permission Permission { get; set; } = null!;
    }
}
