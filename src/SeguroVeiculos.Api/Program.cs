using SeguroVeiculos.Application.Reports;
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
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Seguro de Veiculos API",
        Version = "v1",
        Description = "API para cadastro, consulta e relatorio de medias de seguros de veiculos."
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<SeguroDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Seguro de Veiculos API v1");
    options.RoutePrefix = "swagger";
});
app.UseDefaultFiles();
app.UseStaticFiles();

var seguros = app.MapGroup("/api/seguros")
    .WithTags("Seguros");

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
})
    .WithName("CriarSeguro")
    .WithSummary("Registra um seguro de veiculo")
    .WithDescription("Grava veiculo, segurado e valores calculados do seguro em banco relacional.")
    .Produces<SeguroResponse>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest);

seguros.MapGet("/{id:guid}", async (Guid id, SeguroService service, CancellationToken cancellationToken) =>
{
    var seguro = await service.ObterAsync(id, cancellationToken);
    return seguro is null ? Results.NotFound() : Results.Ok(seguro);
})
    .WithName("PesquisarSeguro")
    .WithSummary("Pesquisa um seguro pelo identificador")
    .Produces<SeguroResponse>(StatusCodes.Status200OK)
    .Produces(StatusCodes.Status404NotFound);

app.MapGet("/api/relatorios/medias-seguros", async (SeguroService service, CancellationToken cancellationToken) =>
{
    var relatorio = await service.GerarRelatorioMediasAsync(cancellationToken);
    return Results.Ok(relatorio);
})
    .WithTags("Relatorios")
    .WithName("GerarRelatorioMediasSeguros")
    .WithSummary("Gera o relatorio JSON com medias aritmeticas dos seguros")
    .Produces<RelatorioMediasSegurosResponse>(StatusCodes.Status200OK);

app.Run();
