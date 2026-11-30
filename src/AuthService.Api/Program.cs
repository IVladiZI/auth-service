using AuthService.Api.Abstractions;
using AuthService.Api.Filters;
using AuthService.Api.Middlewares;
using AuthService.Api.ProblemHandling;
using AuthService.Application;
using AuthService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// API
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ResultToActionResultFilter>();
});
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "Auth Service API", Version = "v1" });
});

// Application e Infrastructure
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Manejo de errores
builder.Services.AddSingleton<IExceptionToProblemDetailsMapper, ExceptionToProblemDetailsMapper>();
builder.Services.AddSingleton<IErrorResponseWriter, ErrorResponseWriter>();
builder.Services.AddTransient<ProblemDetailsMiddleware>();

var app = builder.Build();

app.UseMiddleware<ProblemDetailsMiddleware>(); // primero, para capturar lo que falle después

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Auth Service API v1");
        options.RoutePrefix = string.Empty;
        options.DisplayOperationId();
    });
}

app.MapControllers();
app.Run();