using Microsoft.EntityFrameworkCore;
using Sym.Core.Interfaces;
using Sym.Core.Mapping;
using Sym.Core.Services;
using Sym.Core.UseCases;
using System;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolver = new DefaultJsonTypeInfoResolver();

});

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);
//builder.Services.AddScoped<IModelUseCase, ModelUseCase>();
builder.Services.AddScoped<IModelService, ModelService>();
builder.Services.AddScoped<IFormulaService, FormulaService>();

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
