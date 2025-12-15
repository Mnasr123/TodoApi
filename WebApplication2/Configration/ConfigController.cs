using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using WebApplication2.Configration.attachment;

namespace WebApplication2.Configration
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IOptions<Attachmentoption> options;

        public ConfigController(IConfiguration configuration,
         IOptions<Attachmentoption> options)
        {
            this._configuration = configuration;
            this.options = options;
        }

        [HttpGet]
        [Route("")]
        public ActionResult getconfig()
        {

            var config = new
            {
                AllowedHosts = _configuration["AllowedHosts"],
                Default = _configuration["Logging:LogLevel:Default"],
                DefaultConnection = _configuration["ConnectionStrings:DefaultConnection"],
                attach = options.Value,
                
            };
            return Ok(config);
        }
    }
}
