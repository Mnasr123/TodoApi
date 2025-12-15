namespace WebApplication2.Middleware
{
    public class RateLimitationMiddleware
    {
        private readonly RequestDelegate next;
        private static int _counter;
        private static DateTime DateTime=DateTime.Now ;

        public RateLimitationMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            _counter++;

            
            if(DateTime.Now.Subtract(DateTime).Seconds >10)
            {
                _counter = 1;
                DateTime=DateTime.Now;
                await next(context);
            }
            else
            {
                if(_counter>5)
                {
                    DateTime = DateTime.Now;
                    await context.Response.WriteAsync("rate limted");
                }
                else
                {

                    DateTime=DateTime.Now;
                    await next(context);
                }

            }



        }
    }
}
