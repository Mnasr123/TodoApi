using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace WebApplication2.Filter
{
    public class Senstivityfilter : ActionFilterAttribute
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine("senstivty action!!!!!!!");


        }
    }
}
