using Application.Common.Profiles;
using Infrastructure.Persistence;
using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSingleton(provider =>
{
    var config = new MapperConfiguration(
        cfg => cfg.AddMaps(typeof(JobProfile).Assembly),
        NullLoggerFactory.Instance);
    return config.CreateMapper();
});
builder.Services.AddMediatR(typeof(Application.Jobs.Commands.CreateJobCommand).Assembly);
builder.Services.AddDbContext<CareerBoardDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<Application.Common.Interfaces.IApplicationDbContext>(sp =>
    sp.GetRequiredService<CareerBoardDbContext>());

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
