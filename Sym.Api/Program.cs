using Sym.Core.Interfaces;
using Sym.Core.Services;
using Sym.Core.UseCases;
using Sym.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddScoped<IModelRepository, ModelRepository>();
builder.Services.AddScoped<IModelUseCase, ModelUseCase>();
builder.Services.AddScoped<IModelFormulaService, ModelFormulaService>();
builder.Services.AddScoped<IModelParameterDataService, ModelParameterDataService>();
builder.Services.AddScoped<IModelParameterService, ModelParameterService>();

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
