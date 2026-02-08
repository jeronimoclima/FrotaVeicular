using FrotaVeicular.Data;
using FrotaVeicular.Services.Motorista;
using FrotaVeicular.Services.MovimentacaoDaFrota;
using FrotaVeicular.Services.Veiculos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IVeiculosInterface ,  VeiculosServices>();
builder.Services.AddScoped<IMotoristaInterface, MotoristaService>();
builder.Services.AddScoped<IMovimentacaoInterface, MovimentacaoDaFrotaService>();


builder.Services.AddDbContext<ConexaoBD>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DataBase"));
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("frontend");


app.UseAuthorization();

app.MapControllers();

app.Run();
