using CleanArchitecture.Domain.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Web.Controllers;

// [ApiController] is inherited, so each controller that derives from this class gets it.
[ApiController]
public abstract class ApiController : ControllerBase
{
    protected ObjectResult Problem(Error error)
    {
        int status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => throw new InvalidOperationException($"The error type {error.Type} has no HTTP status."),
        };

        ProblemDetails problem = ProblemDetailsFactory.CreateProblemDetails(
            HttpContext,
            statusCode: status,
            detail: error.Description);

        problem.Extensions["code"] = error.Code;

        return new ObjectResult(problem)
        {
            StatusCode = status,
            ContentTypes = { "application/problem+json" },
        };
    }
}