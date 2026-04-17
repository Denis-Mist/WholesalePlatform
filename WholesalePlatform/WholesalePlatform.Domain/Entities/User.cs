using WholesalePlatform.Domain.Common;
using WholesalePlatform.Domain.Enums;

namespace WholesalePlatform.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? LegalAddress { get; set; }
        public UserType Type { get; set; }
        public ICollection<UserPermission> UserPermissions { get; set; } = new List<UserPermission>();
    }
}
