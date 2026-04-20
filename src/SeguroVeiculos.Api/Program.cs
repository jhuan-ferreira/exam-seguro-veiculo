using SeguroVeiculos.Application.Seguros.Services;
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
builder.Services.AddControllers();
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
    var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await databaseInitializer.InitializeAsync();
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
app.MapControllers();

app.Run();
