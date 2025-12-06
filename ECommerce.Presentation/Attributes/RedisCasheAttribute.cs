using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Attributes
{
    internal class RedisCasheAttribute : ActionFilterAttribute
    {
        public override Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Service Manually
            // Check If Data Exists
            // If Exists -> return Cased Data , Skip Executing End Point
            // If Not -> Execute The EndPoint and Store The Result in Cache If 200 OK Response

            return base.OnActionExecutionAsync(context, next);
        }
    }
}
