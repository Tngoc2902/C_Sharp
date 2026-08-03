namespace Test1.Middleware
{
    public class FistMiddleware
    {
        private readonly RequestDelegate _next;
        public FistMiddleware(RequestDelegate next)
        {

            _next =next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine(context.Request.Path);

            await _next(context);
        }
    }
}
