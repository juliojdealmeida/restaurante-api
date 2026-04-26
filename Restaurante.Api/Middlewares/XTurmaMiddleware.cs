using Microsoft.AspNetCore.Http;

namespace Restaurante.Api.Middlewares
{
    public class XTurmaMiddleware
    {
        private readonly RequestDelegate _next;

        public XTurmaMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Verifica apenas rotas iniciadas em /api
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                // Verifica se o header X-Turma existe
                if (!context.Request.Headers.ContainsKey("X-Turma"))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsync("Header X-Turma não informado.");
                    return; // curto-circuito
                }
            }

            // Segue o fluxo normalmente
            await _next(context);
        }
    }
}