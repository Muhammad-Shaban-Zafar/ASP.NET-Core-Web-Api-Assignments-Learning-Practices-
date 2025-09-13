using CrudUsingInterfaceAndServicesWithMediatr.Data;
using CrudUsingInterfaceAndServicesWithMediatr.Interfaces;
using CrudUsingInterfaceAndServicesWithMediatr.Services;
using CrudUsingInterfaceAndServicesWithMediatr.Validators;
using FluentValidation.AspNetCore;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using Microsoft.AspNetCore.Diagnostics;


var builder = WebApplication.CreateBuilder(args);


// ✅ Register MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

// ✅ Register Services
builder.Services.AddScoped<IStudentService, StudentService>();


// ✅ Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddValidatorsFromAssemblyContaining<CreateStudentValidator>();
builder.Services.AddFluentValidationAutoValidation();



// AutoMapper Register
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());



// ✅ Add Controllers
builder.Services.AddControllers();


// ✅ Configure Swagger (Explicit Version)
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


// Global Exception Handling
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerFeature>();

        if (exceptionHandlerPathFeature?.Error is ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            var errors = validationException.Errors
                .Select(e => e.ErrorMessage)
                .ToList();

            await context.Response.WriteAsJsonAsync(new { errors });
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { error = "Something went wrong." });
        }
    });
});
//End Global Exception Handling



//Middleware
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
