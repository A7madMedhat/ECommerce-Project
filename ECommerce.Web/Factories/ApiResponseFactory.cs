using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ECommerce.Web.Factories
{
    public static class ApiResponseFactory
    {
        public static IActionResult GenerateApiValidationResponse(ActionContext actionContext)
        {
            var Errors = actionContext.ModelState.Where(X=>X.Value.Errors.Count > 0)
                                                 .ToDictionary(X=>X.Key , X=>X.Value.Errors.Select(X=>X.ErrorMessage))
                                                 .ToArray();
            var Problem = new ProblemDetails()
            {
                Title = "Validation Errors",
                Detail = "One r More Validation errors occurred",
                Status = StatusCodes.Status400BadRequest ,
                Extensions = { { "Errors" , Errors} }
            };
            return new BadRequestObjectResult(Problem);

        }       
    }
}
