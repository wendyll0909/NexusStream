using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using NexusStream.API.DTOs;

namespace NexusStream.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        private readonly ILogger<ValidationFilter> _logger;

        public ValidationFilter(ILogger<ValidationFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if (!context.ModelState.IsValid)
            {
                var errors = context.ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                _logger.LogWarning("Validation failed for {Action} with errors: {@Errors}",
                    context.ActionDescriptor.DisplayName, errors);

                var response = ApiResponseDTO<object>.ErrorResponse(
                    "Validation failed. Please check your input.",
                    errors.SelectMany(e => e.Value ?? new string[0]).ToList()
                );

                context.Result = new BadRequestObjectResult(response);
                return;
            }

            await next();
        }
    }
}