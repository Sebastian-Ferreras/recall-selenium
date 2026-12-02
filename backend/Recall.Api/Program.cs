using Recall.Api.Extensions;
using Recall.Api.Middleware;
using Recall.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSwaggerWithBearer();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddJwtAuthentication();
builder.Services.AddApplicationServices();
builder.Services.AddFrontendCors(builder.Configuration);
builder.Services.AddFrontendFiles(builder.Configuration, builder.Environment);

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsExtensions.FrontendPolicy);
app.UseFrontendFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.Services.ApplyMigrationsAsync();

await app.RunAsync();
