using System.Net;
using System.Text.Json;

namespace GestionCommerciale.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            // On laisse la requête continuer normalement vers le contrôleur
            await _next(context);
        }
        catch (Exception ex)
        {
            // Si une exception non gérée survient n'importe où dans le pipeline,
            // on l'intercepte ici pour renvoyer une réponse JSON propre.
            _logger.LogError(ex, "Erreur non gérée");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var reponse = new
            {
                statusCode = 500,
                message = "Une erreur interne est survenue. Veuillez réessayer plus tard."
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(reponse));
        }
    }
}