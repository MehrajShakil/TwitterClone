using Microsoft.AspNetCore.Authorization;

namespace TwitterClone.Api.Attributes
{
    public class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string permission)
        {
            // Points at the policy with the same name that Program.cs registers.
            Policy = permission;
        }
    }
}
