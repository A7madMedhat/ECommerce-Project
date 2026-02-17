using ECommerce.Services.Exceptions;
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
                await HandelNotFoundEndPointAsync(context);
            }
            catch (Exception ex)
            {
                // Logging
                logger.LogError(ex, "SomeThing Went Wrong");
                // Return Custom Error Response
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                var Problem = new ProblemDetails()
                {
                    Title = " Error While Processing HTTP Request",
                    Detail = ex.Message,
                    Status = ex switch
                    {
                        NotFoundException => StatusCodes.Status404NotFound,
                        _ => StatusCodes.Status500InternalServerError

                    },
                    Instance = context.Request.Path
                };
                context.Response.StatusCode = Problem.Status.Value;
                await context.Response.WriteAsJsonAsync(Problem);
            }
        }

        private static async Task HandelNotFoundEndPointAsync(HttpContext context)
        {
            if (context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted)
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
    }
}
