var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/health/live", () => Results.Ok(new { status = "Live" }))
    .WithName("LiveHealthCheck");

app.MapGet("/health/ready", () => Results.Ok(new { status = "Ready" }))
    .WithName("ReadyHealthCheck");

/* ^ app.MapApplicationsHealthChecks(); ^ */

app.Run();
