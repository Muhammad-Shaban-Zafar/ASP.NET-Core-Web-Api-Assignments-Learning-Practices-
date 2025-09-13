using MyWebApi.Infrastructure.Data;
using MyWebApi.Application.Interfaces;
using MyWebApi.Infrastructure.Services;
using MyWebApi.Application.Validators;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Microsoft.AspNetCore.Diagnostics;
using MyWebApi.Application.Features.Students.Handlers;
using Microsoft.AspNetCore.Mvc;


var builder = WebApplication.CreateBuilder(args);


// ✅ Register MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateStudentHandler).Assembly));


// ✅ Register Services
builder.Services.AddScoped<IStudentService, StudentService>();


// ✅ Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// ✅ FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateStudentValidator>();
builder.Services.AddFluentValidationAutoValidation();


// ✅ AutoMapper Register
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());


// ✅ Add Controllers
builder.Services.AddControllers();



// ✅ Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Student API",
        Version = "v1",
        Description = "ASP.NET Core Web API using MediatR, Interfaces & Services"
    });
});

var app = builder.Build();


// ========== GLOBAL EXCEPTION HANDLER (run in ALL environments) ==========
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerFeature>();

        if (exceptionHandlerPathFeature?.Error is FluentValidation.ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            // Convert FluentValidation errors to simple list or dictionary as you prefer
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            // Default ASP.NET style (similar to what you saw for POST)
            var details = new ValidationProblemDetails(errors)
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                Title = "One or more validation errors occurred.",
                Status = StatusCodes.Status400BadRequest
            };

            // include traceId like default behavior
            var payload = new
            {
                details.Type,
                details.Title,
                details.Status,
                details.Errors,
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsJsonAsync(payload);
            return;
        }

        // Non-validation exceptions
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Something went wrong." });
    });
});
// ======================================================================


// ✅ Middleware 
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Student API v1");
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
