using Application.Common.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Serilog.Core;
using System.Security.Claims;

namespace PetProjectCoffe.Middleware
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            int statusCode;
            string title;
            string detail;

            switch (exception)
            {
                case NotFoundException:
                    statusCode = StatusCodes.Status404NotFound;
                    title = "Не найдено";
                    detail = exception.Message;
                    break;

                case ConflictException:
                    statusCode = StatusCodes.Status409Conflict;
                    title = "Конфликт данных";
                    detail = exception.Message;
                    break;

                case BadRequestException:
                    statusCode = StatusCodes.Status400BadRequest;
                    title = "Неккоректные данные";
                    detail = exception.Message;
                    break;

                case UnauthorizedException:
                    statusCode = StatusCodes.Status401Unauthorized;
                    title = "Не авторизован";
                    detail = "Доступ запрещен";
                    break;

                default:
                    statusCode = StatusCodes.Status500InternalServerError;
                    title = "Внутренняя ошибка сервера";
                    detail = "Произошла непредвиденная ошибка. Попробуйте позже.";
                    break;
            }

            var userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
             ?? httpContext.User.FindFirstValue("sub")
             ?? "Anonymous";


            if (statusCode >= StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Непредвиденная ошибка сервера: {Message}", exception.Message);
            
            else
                _logger.LogWarning("Бизнес-ошибка ({StatusCode}): {Message}", statusCode, exception.Message);


            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            };

            await httpContext.Response.WriteAsJsonAsync(problemDetails, ct);

            return true;

        }
    }
}
