using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Web.CustomMiddleWares
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger logger;

        public ExceptionHandlerMiddleware(RequestDelegate _next , ILogger<ExceptionHandlerMiddleware> _logger)
        {
            next = _next;
            logger = _logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next.Invoke(context);
                if(context.Response.StatusCode == StatusCodes.Status404NotFound)
                {
                    var Response = new ProblemDetails()
                    {
                        Title = "Error While Processing The HTTp Request - End Point Not Found",
                        Detail = $"EndPoint {context.Request.Path} Not Found",
                        Status = StatusCodes.Status404NotFound,
                        Instance = context.Request.Path
                    };
                    await context.Response.WriteAsJsonAsync(Response);
                }
            }
            catch (Exception ex)
            {
                // Logging
                logger.LogError(ex, "SomeThing Went Wrong");
                // Return Custom Error Response
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var Problem = new ProblemDetails()
                {
                    Title = " Internal Server Error",
                    Detail = ex.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Instance = context.Request.Path
                };
                await context.Response.WriteAsJsonAsync(Problem);
            }
        }

    }
}
