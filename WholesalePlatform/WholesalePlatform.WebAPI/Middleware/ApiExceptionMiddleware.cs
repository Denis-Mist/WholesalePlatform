using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace WholesalePlatform.WebAPI.Middleware;

public sealed class ApiExceptionMiddleware : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

            var details = new ValidationProblemDetails(errors)
            {
                Title = "Validation failed",
                Status = StatusCodes.Status400BadRequest
            };

            context.Response.StatusCode = details.Status.Value;
            await context.Response.WriteAsJsonAsync(details);
        }
        catch (UnauthorizedAccessException ex)
        {
            var details = new ProblemDetails
            {
                Title = "Unauthorized",
                Detail = ex.Message,
                Status = StatusCodes.Status401Unauthorized
            };

            context.Response.StatusCode = details.Status.Value;
            await context.Response.WriteAsJsonAsync(details);
        }
        catch (KeyNotFoundException ex)
        {
            var details = new ProblemDetails
            {
                Title = "Not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            };

            context.Response.StatusCode = details.Status.Value;
            await context.Response.WriteAsJsonAsync(details);
        }
        catch (InvalidOperationException ex)
        {
            var details = new ProblemDetails
            {
                Title = "Conflict",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            };

            context.Response.StatusCode = details.Status.Value;
            await context.Response.WriteAsJsonAsync(details);
        }
        catch (Exception ex)
        {
            var details = new ProblemDetails
            {
                Title = "Internal server error",
                Detail = ex.Message,
                Status = (int)HttpStatusCode.InternalServerError
            };

            context.Response.StatusCode = details.Status.Value;
            await context.Response.WriteAsJsonAsync(details);
        }
    }
}

