using Microsoft.EntityFrameworkCore;
using Sym.Core.Interfaces;
using Sym.Core.Services;
using Sym.Core.UseCases;
using Sym.Infrastructure.Mappings;
using Sym.Infrastructure.Persistence;
using Sym.Infrastructure.Repositories;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<SymDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddScoped<IModelMapper, ModelMapper>();
builder.Services.AddScoped<IModelRepository, ModelRepository>();
builder.Services.AddScoped<IModelUseCase, ModelUseCase>();
builder.Services.AddScoped<IModelService, ModelService>();
builder.Services.AddScoped<IFormulaService, FormulaService>();
builder.Services.AddScoped<IParameterService, ParameterService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
