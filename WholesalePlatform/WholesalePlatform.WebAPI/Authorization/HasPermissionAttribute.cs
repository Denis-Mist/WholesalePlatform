using Microsoft.AspNetCore.Authorization;

namespace WholesalePlatform.WebAPI.Authorization
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission) : base(permission) { }
    }
}
