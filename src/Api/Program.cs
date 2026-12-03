using Api.Datos;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<DbMigrador>();
builder.Services.AddSingleton<FabricaConexion>();

var app = builder.Build();

var migrador = app.Services.GetRequiredService<DbMigrador>();
await migrador.EjecutarAsync();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();