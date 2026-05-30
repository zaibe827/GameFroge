using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;

namespace GameStore.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Authentication");

        group.MapPost("/register", async (
            RegisterDto dto,
            IAuthService authService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var response = await authService.RegisterAsync(dto, cancellationToken);
                return Results.Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        })
        .WithSummary("Register a new user account");

        group.MapPost("/login", async (
            LoginDto dto,
            IAuthService authService,
            CancellationToken cancellationToken) =>
        {
            var response = await authService.LoginAsync(dto, cancellationToken);
            return response is not null
                ? Results.Ok(response)
                : Results.Unauthorized();
        })
        .WithSummary("Login and receive a JWT token");

        group.MapGet("/me", (HttpContext context) =>
        {
            var user = context.User;
            if (user.Identity?.IsAuthenticated != true)
                return Results.Unauthorized();

            return Results.Ok(new
            {
                Username = user.Identity.Name,
                Email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value,
                Role = user.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value
            });
        })
        .RequireAuthorization()
        .WithSummary("Get current authenticated user profile");
    }
}
