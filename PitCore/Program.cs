using Microsoft.EntityFrameworkCore;
using PitCore.Data;
using PitCore.Repository;
using PitCore.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleSpecification, VehicleSpecificationRepository>();

//builder.Services.AddScoped<ICustomerServices, CustomerServices>();
//builder.Services.AddScoped<IVehicleServices, VehicleServices>();
//builder.Services.AddScoped<IVehicleSpecificationServices, VehicleSpecificationServices>();

builder.Services.AddDbContext<PitCoreDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
