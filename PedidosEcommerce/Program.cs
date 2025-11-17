using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PedidosEcommerce.DataContext;
using PedidosEcommerce.Services;
using PedidosEcommerce.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Singleton para o armazenamento em memória
builder.Services.AddSingleton<AppDbContext>();

// Injeção de Dependência dos Serviços
builder.Services.AddScoped<IHistoricoInterface, HistoricoService>();
builder.Services.AddScoped<IClienteInterface, ClienteService>(); // Assumindo que ClienteService existe
builder.Services.AddScoped<IProdutoInterface, ProdutoService>(); // Assumindo que ProdutoService existe
builder.Services.AddScoped<IPedidoInterface, PedidosService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IClienteInterface, ClienteService >();

builder.Services.AddDbContext<AppDbContext>(options =>
{ 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));  
});

// Habilitar CORS para o frontend Angular rodando em localhost:4200
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        builder =>
        {
            builder.WithOrigins("http://localhost:4200")
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Usa a política CORS
app.UseCors("AllowAngularApp");

app.UseAuthorization();

app.MapControllers();

app.Run();
