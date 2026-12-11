using Auth0.AspNetCore.Authentication.Api;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using PropertiesV2.API.ExceptionHandling;
using PropertiesV2.API.Profiles;
using PropertiesV2.Application.Activity.Queries;
using PropertiesV2.Application.Behaviour;
using PropertiesV2.Application.Profiles;
using PropertiesV2.Infrastructure.Data;
using PropertiesV2.Infrastructure.Repositories;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Host
    .UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        containerBuilder.RegisterType<PropertiesRepository>().As<IPropertyRepository>().InstancePerLifetimeScope();
    });

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddAutoMapper(cfg => { },
    typeof(PropertyEntityProfile),
    typeof(GetPropertyByIdRequestProfile));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetPropertiesListQuery).Assembly));
builder.Services.AddValidatorsFromAssemblyContaining<GetPropertyByIdValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehaviour<,>));
builder.Services.AddDbContext<PropertiesDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
        ?? throw new InvalidOperationException("ConnectionStrings:Default is required"),
    b => b.MigrationsAssembly("PropertiesV2.Infrastructure")));
builder.Services.AddAuth0ApiAuthentication(options =>
{
    options.Domain = builder.Configuration["Auth0:Domain"] ?? throw new InvalidOperationException("Auth0:Domain is required");
    options.Audience = builder.Configuration["Auth0:Audience"] ?? throw new InvalidOperationException("Auth0:Audience is required");
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("read:properties", p => p.RequireAuthenticatedUser().RequireAssertion(c => HasScope(c.User, "read:properties")));
    options.AddPolicy("write:properties", p => p.RequireAuthenticatedUser().RequireAssertion(c => HasScope(c.User, "write:properties")));
    options.AddPolicy("delete:properties", p => p.RequireAuthenticatedUser().RequireAssertion(c => HasScope(c.User, "delete:properties")));
});
builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p
    .WithOrigins("http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<PropertiesDbContext>().Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseExceptionHandler();
app.UseCors("Frontend");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

static bool HasScope(ClaimsPrincipal user, string scope) =>
    user.FindAll("scope").SelectMany(c => c.Value.Split(' ')).Contains(scope);