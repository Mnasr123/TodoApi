using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Polly;
using System.Security.Claims;
using System.Security.Principal;
using WebApplication2.Data;
using WebApplication2.Sevices;

namespace WebApplication2.Controllers 
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly ILogger<CategoriesController> logger;
        private readonly ApplicationsDbcontext dbcontext;

        public CategoriesController(ILogger<CategoriesController> logger,ApplicationsDbcontext dbcontext)
        {
            this.logger = logger;
            this.dbcontext = dbcontext;
        }


        [HttpGet]
        [Route("")]
        //لالغاء صلاحيه الدخول
        [AllowAnonymous]
        public ActionResult<Category> GetCatbyId( int id) 
       {
        
          var record=  dbcontext.Set<Category>().Find(id);

            return record==null ? NotFound() : Ok(record);

        }

        [HttpGet]
        [Route("GetCategories")]
        [CheckPermission(Permission.AddProducts)]
        public IEnumerable<Category> GetCategories() 
        {
            var record = dbcontext.Set<Category>();

            return record.ToList();


        }



        [HttpGet]
        [Route("Id")]
        //[Authorize(Roles = "Admin,SuperUser")]///دة او دة
        //[Authorize(Policy= "SuperAdmin")]
        //[Authorize(Policy = "Employee")]
        [Authorize(Roles = "Admin")]///دة الاول
        [Authorize(Policy = "age")]
        //[Authorize(Roles = "SuperUser")]///ودة كمان لازم تتحقق
        public ActionResult<IEnumerable<Category>> GetAll()
        {

            //var name = User.Identity?.Name;
            //var id = ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var record = dbcontext.Set<Category>();

            return record.ToList();


        }

    }
}
