using Api.Datos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(opciones =>
    {
        opciones.InvalidModelStateResponseFactory = contexto =>
        {
            var lstMensajes = new List<string>();

            foreach (var entrada in contexto.ModelState.Values)
            {
                foreach (var error in entrada.Errors)
                {
                    lstMensajes.Add(error.ErrorMessage);
                }
            }

            var fabricaProblemas = contexto.HttpContext.RequestServices
                .GetRequiredService<ProblemDetailsFactory>();

            var problema = fabricaProblemas.CreateProblemDetails(
                contexto.HttpContext,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Parametros invalidos",
                detail: string.Join(", ", lstMensajes));

            return new ObjectResult(problema)
            {
                StatusCode = StatusCodes.Status400BadRequest
            };
        };
    });

// Errores inesperados (500) tambien con formato de problema
builder.Services.AddProblemDetails(opciones =>
{
    opciones.CustomizeProblemDetails = contexto =>
    {
        if (contexto.ProblemDetails.Status == StatusCodes.Status500InternalServerError)
        {
            contexto.ProblemDetails.Title = "Error interno";
            contexto.ProblemDetails.Detail = "Ocurrio un error inesperado";
        }
    };
});

builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<DbMigrador>();
builder.Services.AddSingleton<FabricaConexion>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();


var migrador = app.Services.GetRequiredService<DbMigrador>();
await migrador.EjecutarAsync();

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();

app.MapControllers();

app.Run();