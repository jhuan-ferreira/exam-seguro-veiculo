using SeguroVeiculos.Application.Seguros;
using SeguroVeiculos.Domain.Services;
using SeguroVeiculos.Infrastructure;
using SeguroVeiculos.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});
builder.Services.AddSingleton<CalculadoraSeguro>();
builder.Services.AddScoped<SeguroService>();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SeguroDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

var seguros = app.MapGroup("/api/seguros");

seguros.MapPost("/", async (CriarSeguroRequest request, SeguroService service, CancellationToken cancellationToken) =>
{
    try
    {
        var response = await service.CriarAsync(request, cancellationToken);
        return Results.Created($"/api/seguros/{response.Id}", response);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { erro = exception.Message });
    }
});

seguros.MapGet("/{id:guid}", async (Guid id, SeguroService service, CancellationToken cancellationToken) =>
{
    var seguro = await service.ObterAsync(id, cancellationToken);
    return seguro is null ? Results.NotFound() : Results.Ok(seguro);
});

app.MapGet("/api/relatorios/medias-seguros", async (SeguroService service, CancellationToken cancellationToken) =>
{
    var relatorio = await service.GerarRelatorioMediasAsync(cancellationToken);
    return Results.Ok(relatorio);
});

app.Run();
