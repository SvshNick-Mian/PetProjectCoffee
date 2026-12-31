using Application.DependencyInjection;
using Infrastructure;
using PetProjectCoffe.DependencyInjection;
using PetProjectCoffe.Extensions;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddWebApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.AddSerilogLogging();

var app = builder.Build();

await app.ApplyMigrationsAsync();
await app.SeedAdminAsync();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "PetProjectCoffee API v1");
    });

}


app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseUserLogging();

app.MapControllers();

app.Run();
