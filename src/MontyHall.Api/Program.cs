var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Built-in OpenAPI document, served at /openapi/v1.json.
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI at /swagger, reading the built-in OpenAPI document.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MontyHall API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
