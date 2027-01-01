using System;
using System.Linq;
using System.Threading.Tasks;
using Core.Utilities.Security;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Core.Extensions
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
            {
                // İstemci bağlantıyı kesti, yazılacak bir cevap yok.
            }
            catch (Exception e) when (!httpContext.Response.HasStarted)
            {
                await HandleExceptionAsync(httpContext, e);
            }
        }

        private Task HandleExceptionAsync(HttpContext httpContext, Exception e)
        {
            var details = e switch
            {
                ValidationException validation => new ValidationErrorDetails
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = validation.Message,
                    Errors = validation.Errors.Select(x => new ValidationError(x.PropertyName, x.ErrorMessage))
                },
                BadHttpRequestException badRequest => Error(badRequest.StatusCode, "Geçersiz istek."),
                AuthorizationException { IsAuthenticated: false } => Error(StatusCodes.Status401Unauthorized, e.Message),
                AuthorizationException => Error(StatusCodes.Status403Forbidden, e.Message),
                DbUpdateConcurrencyException => Error(StatusCodes.Status404NotFound, "Kayıt bulunamadı."),
                DbUpdateException => Error(StatusCodes.Status409Conflict, "İşlem mevcut kayıtlarla çakışıyor."),
                _ => Error(StatusCodes.Status500InternalServerError, "Internal Server Error")
            };

            if (e is DbUpdateException || details.StatusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(e, "{Method} {Path} isteği başarısız oldu", httpContext.Request.Method, httpContext.Request.Path);
            }

            httpContext.Response.ContentType = "application/json; charset=utf-8";
            httpContext.Response.StatusCode = details.StatusCode;
            return httpContext.Response.WriteAsync(details.ToString());
        }

        private static ErrorDetails Error(int statusCode, string message) =>
            new() { StatusCode = statusCode, Message = message };
    }
}
