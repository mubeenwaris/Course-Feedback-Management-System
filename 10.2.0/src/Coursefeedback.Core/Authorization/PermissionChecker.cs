using Abp.Authorization;
using Coursefeedback.Authorization.Roles;
using Coursefeedback.Authorization.Users;

namespace Coursefeedback.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
