using System.Net;

namespace Catalogo.Middlewares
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro durante o processamento da requisição.");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext httpContext, Exception exception)
        {
            httpContext.Response.ContentType = "application/json";
            httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                statusCode = httpContext.Response.StatusCode,
                message = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
                detailedMessage = exception.Message 
            };

            return httpContext.Response.WriteAsJsonAsync(response);
        }
        
    }
}
