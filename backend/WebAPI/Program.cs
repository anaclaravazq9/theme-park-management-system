using ServiciosFactory;
using WebAPI.Filtros;

var builder = WebApplication.CreateBuilder(args);

// Habilitar CORS para Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy => policy
            .WithOrigins(builder.Configuration.GetValue<string>("AllowedOrigins")?.Split(',') ?? []) // URL de front Angular, se lee desde appsettings.json
            .AllowAnyHeader()
            .AllowAnyMethod());
});

builder.Services.AddControllers(
    options => options.Filters.Add<FiltroExcepciones>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddServices();

var useDockerDb = builder.Configuration.GetValue<bool>("UseDockerDb");

var connectionString = useDockerDb
    ? builder.Configuration.GetConnectionString("ParqueDbDocker")
    : builder.Configuration.GetConnectionString("ParqueDb");

builder.Services.AddConnectionString(connectionString!);

InicializadorServicios.ConfigurarPlugins();

var app = builder.Build();

app.UseCors("AllowAngular"); // Habilitar CORS para Angular

if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
