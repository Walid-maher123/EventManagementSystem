using DTOs;
using Microsoft.AspNetCore.Http;
using ServiceImplementationLayer.Exceptions;

namespace EventManagementSystem
{
    public class CustomException
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomException> _logger;

        public CustomException(RequestDelegate next, ILogger<CustomException> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred.");
                var statusCode = ex switch
                {
                    FoundEmailException => StatusCodes.Status404NotFound,
                    CategoryByIdNotFoundException => StatusCodes.Status404NotFound,
                    EventByIdNotFoundException => StatusCodes.Status404NotFound,
                    DatabaseOperationException  => StatusCodes.Status500InternalServerError,
                    RegistrationByIdNotFound   => StatusCodes.Status404NotFound,
                    _ => StatusCodes.Status500InternalServerError
                };
                var Response = new ErrorToReturn
                {
                    StatusCode = statusCode,
                    Message = ex.Message
                };
                await context.Response.WriteAsJsonAsync(Response);
            }
        }
    }
}
