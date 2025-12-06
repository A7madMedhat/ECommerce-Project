using ECommerce.Services_Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int duration;

        public RedisCacheAttribute(int Duration = 5)
        {
            duration = Duration;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service Manually
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            // Check If Data Exists
            var CacheKey = CreateCacheKey(context.HttpContext.Request);
            var CacheValue = await CacheService.GetAsync(CacheKey);
            // If Exists -> return Cased Data , Skip Executing End Point
            if(CacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = CacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            // If Not -> Execute The EndPoint and Store The Result in Cache If 200 OK Response

            var ExecutedContext = await next.Invoke();
            if(ExecutedContext.Result is ObjectResult result && result.StatusCode == StatusCodes.Status200OK)
            {
                await CacheService.SetAsync(CacheKey, result.Value!, TimeSpan.FromMinutes(duration));
            }

        }

        private string CreateCacheKey(HttpRequest request)
        {
            var Key = new StringBuilder();
            Key.Append($"{request.Path}");
            foreach (var item in request.Query.OrderBy(X=>X.Key))
            {
                Key.Append($"|{item.Key}-{item.Value}");
            }
            return Key.ToString();
        }
    }
}
