using Autofac;
using Autofac.Extensions.DependencyInjection;
using FluentValidation;
using PropertiesV2.API.Profiles;
using PropertiesV2.Application.Activity.Queries;
using PropertiesV2.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Host
    .UseServiceProviderFactory(new AutofacServiceProviderFactory())
    .ConfigureContainer<ContainerBuilder>(containerBuilder =>
    {
        //containerBuilder.RegisterModule(new ApplicationModule());
        //containerBuilder.RegisterModule(new InfrastructureModule(builder.Configuration));
    });

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfile), typeof(GetPropertyByIdProfile), typeof(GetPropertiesListProfile));
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetPropertiesListQuery).Assembly));
builder.Services.AddScoped<IPropertyRepository, PropertiesRepository>();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
//builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehaviour<,>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.

//builder.Services.AddControllers();
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

//app.Run();
