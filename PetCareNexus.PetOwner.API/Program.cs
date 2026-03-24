// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Entry point for the PetOwner Service API
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using PetCareNexus.PetOwner.Application.Services;
using PetCareNexus.PetOwner.Infrastructure.Data;
using PetCareNexus.PetOwner.Infrastructure.Repositories;

namespace PetCareNexus.PetOwner.API;

/// <summary>
/// Main entry point for the PetOwner microservice.
/// This configures all the services, middleware, and HTTP pipeline.
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add Controllers
        builder.Services.AddControllers();

        // Add Swagger/OpenAPI
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "PetOwner Service API",
                Version = "v1",
                Description = "Manages pet owner information and profiles for Wisdom Pet Medicine",
                Contact = new OpenApiContact
                {
                    Name = "Hemant Vijay",
                    Email = "contact@example.com"
                }
            });
        });

        // Configure Database
        builder.Services.AddDbContext<PetOwnerDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection"),
                sqlOptions => sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(30),
                    errorNumbersToAdd: null)));

        // Configure AutoMapper
        builder.Services.AddAutoMapper(typeof(Application.Mapping.MappingProfile));

        // Configure FluentValidation
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddFluentValidationClientsideAdapters();
        builder.Services.AddValidatorsFromAssemblyContaining<Application.Validators.CreatePetOwnerValidator>();

        // Register Repositories
        builder.Services.AddScoped<IPetOwnerRepository, PetOwnerRepository>();

        // Register Services
        builder.Services.AddScoped<IPetOwnerService, PetOwnerService>();

        // Configure CORS
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        // Build the application
        var app = builder.Build();

        // Configure the HTTP request pipeline
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "PetOwner Service API v1");
                c.RoutePrefix = "swagger";
            });
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
