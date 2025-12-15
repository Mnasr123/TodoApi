using System.Diagnostics;

namespace WebApplication2.Middleware
{
    public class ProfilingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ProfilingMiddleware> logger;

        public ProfilingMiddleware(RequestDelegate next,ILogger<ProfilingMiddleware> logger) 
        {
            this.next = next;
            this.logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            var stopwatch=new Stopwatch();
            stopwatch.Start();
            await next(context);
            stopwatch.Stop();
            logger.LogInformation(stopwatch.ElapsedMilliseconds.ToString()+"ms"+context.Request.Path.ToString());
        }
    }
}
