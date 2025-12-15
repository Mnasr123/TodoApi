using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace WebApplication2.Authentication
{
    public class BasicAuthentication : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public BasicAuthentication(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder, ISystemClock clock) : base(options, logger, encoder, clock)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.ContainsKey("Authorization"))
                return Task.FromResult(AuthenticateResult.NoResult());

            if (!AuthenticationHeaderValue.TryParse(Request.Headers["Authorization"], out var authHeader))
                return Task.FromResult(AuthenticateResult.Fail("Unknown Scheme"));

            //if (!authHeader.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase))
            //    return Task.FromResult(AuthenticateResult.Fail("Unknown Scheme2"));

            var encode = authHeader.Parameter;
            if (encode != null)
            {
                var decode = Encoding.UTF8.GetString(Convert.FromBase64String(encode));
                var usernameandpass = decode.Split(':'); if (usernameandpass[0] != "admin" || usernameandpass[1] != "Pass")
                    return Task.FromResult(AuthenticateResult.Fail("invaild"));
                var identitt = new ClaimsIdentity(new Claim[]
          {
            new Claim(ClaimTypes.NameIdentifier,"1"),
            new Claim(ClaimTypes.Name,usernameandpass[0])

          }, "Basic");
                var principal = new ClaimsPrincipal(identitt);
                var ticet = new AuthenticationTicket(principal, "Basic");

                return Task.FromResult(AuthenticateResult.Success(ticet));
          
            }
            else
                return Task.FromResult(AuthenticateResult.NoResult());

        }

    }
}
