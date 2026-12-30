using ClinicManagementSystem;
using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.Profiles;
using ClinicManagementSystem.Repositories.Implementation;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Implementation;
using ClinicManagementSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddScoped(
    typeof(IGenaricRepository<,>),
    typeof(GenaricRepository<,>)
);
// Add the ClinicRepository and ClinicService
//builder.Services.AddScoped<IClinicRepository, ClinicRepository>();
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();

builder.Services.AddAutoMapper(config=>config.AddProfile(new MappingProfile()));
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();
await app.MigrateAndSeedAsync();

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
