using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace WebApplication2.Data
{
    public class PermissionBasic(ApplicationsDbcontext dbcontext) : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
          
            ///لو ميسود واخدة CheckPermission 
            var att = (CheckPermission)context.ActionDescriptor.EndpointMetadata.FirstOrDefault(a => a is CheckPermission);
            if (att != null)
            {
                ///واشوفةهل  بريماشن اللى جواها  متاح للمستخدم دة ولالا 
                
                var identity = context.HttpContext.User.Identity as ClaimsIdentity;
                if (identity != null && identity.IsAuthenticated)
                {

                    var userId = int.Parse(identity.FindFirst(ClaimTypes.NameIdentifier).Value);

                    var perm = dbcontext.Set<UserPermission>().FirstOrDefault(a => a.Id == (int)att.Permission && a.UserId == userId);
                    if (perm==null)
                    {
                        context.Result = new ForbidResult();


                    }
                   

                }
                else
                    context.Result = new ForbidResult();
                
            }
             
        }
    }
}
