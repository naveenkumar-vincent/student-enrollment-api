using FluentValidation;
using FluentValidation.AspNetCore;
using Mapster;
using MediatR;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Application.Interfaces;
using StudentEnrollmentApp.Application.Mappings;
using StudentEnrollmentApp.Application.Validators;
using StudentEnrollmentApp.GraphQL;
using StudentEnrollmentApp.Infrastructure.Persistence;
using StudentEnrollmentApp.Infrastructure.Repositories;
using StudentEnrollmentApp.Application.Commands.CreateStudent;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var config = builder.Configuration;

// Use env var or config.ConnectionString
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

// Register repository and other services
services.AddScoped<IStudentRepository, StudentRepository>();

// Mapster
MapsterConfig.RegisterMappings();
services.AddMapster();

// MediatR (scan current assembly)
//services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Program>());
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly(),
                                       typeof(CreateStudentHandler).Assembly));

// FluentValidation
services.AddFluentValidationAutoValidation();
services.AddValidatorsFromAssemblyContaining<StudentValidator>();

// GraphQL - HotChocolate
services
    .AddGraphQLServer()
    .AddQueryType<StudentQuery>()
    .AddMutationType<StudentMutation>()
    .AddFiltering()
    .AddSorting()
    .AddProjections()
    .AddType<StudentEnrollmentApp.Domain.Entities.Student>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

services.AddEndpointsApiExplorer();
//services.AddSwaggerGen();

var app = builder.Build();

//app.UseSwagger();
//app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Seed sample data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    DatabaseSeeder.Seed(dbContext);
}

app.UseHttpsRedirection();

app.UseRouting();
app.UseAuthorization();

app.MapControllers();
app.MapGraphQL("/graphql");

app.Run();