using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Text;
using WebApplication2.Configration;
using WebApplication2.Configration.attachment;
using WebApplication2.Data;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(
         IOptions<JwtPtions> options, ApplicationsDbcontext dbcontext) : ControllerBase
    {



        [HttpPost]
        [Route("auth")]
        public ActionResult<string> gettoken(AuthenticationRequest authenticationRequest)
        {
            var check = dbcontext.Set<User>().SingleOrDefault(a => a.Name == authenticationRequest.username && a.Password == authenticationRequest.password);
            if (check != null)
            {
                var token = new JwtSecurityTokenHandler();

                var tokendesc = new SecurityTokenDescriptor
                {

                    Issuer = options.Value.Issuer,
                    Audience = options.Value.Audience,
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Value.SigningKey)),
                    SecurityAlgorithms.HmacSha256),
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new(ClaimTypes.NameIdentifier,check.Id.ToString()),
                    new(ClaimTypes.Name,check.Name.ToString()),
                    new(ClaimTypes.Role,"Admin"),
                    new(ClaimTypes.Role,"SuperUser"),
                    new ("Usertype","Employeesss"),
                     new ("Dateofbirth","1800-07-13")
                    })
                };
                var secrurty = token.CreateToken(tokendesc);
                var access = token.WriteToken(secrurty);
                return Ok(access);
            }
            else
                return Unauthorized();
        }


    }
}

