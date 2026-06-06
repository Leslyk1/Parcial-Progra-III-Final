namespace ApiProductosMysql.Middlewares
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IConfiguration configuration)
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                string apiKeyCorrecta = configuration["ApiKey"] ?? "";

                if (!context.Request.Headers.ContainsKey("X-API-KEY"))
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Falta la API KEY");
                    return;
                }

                string apiKeyRecibida = context.Request.Headers["X-API-KEY"].ToString();

                if (apiKeyRecibida != apiKeyCorrecta)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("API KEY incorrecta");
                    return;
                }
            }

            await _next(context);
        }
    }
}