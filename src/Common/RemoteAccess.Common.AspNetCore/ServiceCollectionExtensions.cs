using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using RemoteAccess.Common.AspNetCore.Errors;
using RemoteAccess.Common.Errors;

namespace RemoteAccess.Common.AspNetCore;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            ProblemDetailsSupport.Complete(context.ProblemDetails, context.HttpContext));
        services.AddExceptionHandler<ApiExceptionHandler>();
        services.Configure<MvcOptions>(options => options.Filters.Add(new ProblemDetailsResultFilter()));
        services.AddSingleton<IAuthorizationMiddlewareResultHandler, ErrorAuthorizationResultHandler>();
        services.PostConfigure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Where(pair => pair.Value?.Errors.Count > 0)
                .ToDictionary(pair => pair.Key, _ => new[] { ValidationErrorMessages.FieldInvalid });
            var error = new ErrorResponse(ErrorKind.Validation, ErrorCodes.ValidationFailed,
                ValidationErrorMessages.RequestInvalid, errors);
            var result = new ObjectResult(ProblemDetailsSupport.Create(error, context.HttpContext))
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
            result.ContentTypes.Add("application/problem+json");
            return result;
        });
        return services;
    }

    public static IApplicationBuilder UseErrorStatusPages(this IApplicationBuilder app) =>
        app.UseStatusCodePages(async context =>
        {
            var problem = new ProblemDetails { Status = context.HttpContext.Response.StatusCode };
            ProblemDetailsSupport.Complete(problem, context.HttpContext);
            await ProblemDetailsSupport.Write(context.HttpContext, problem,
                context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>(),
                context.HttpContext.RequestAborted);
        });
}
