using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using GastosResidenciais.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// Serviços
// ---------------------------------------------------------------------

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Serializa enums como texto (ex: "Receita" / "Despesa") em vez de números,
        // deixando o contrato da API mais legível para o front-end.
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Persistência em SQLite: o arquivo "gastos.db" é criado na pasta da aplicação
// e os dados permanecem salvos mesmo após fechar o programa (requisito de persistência).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=gastos.db"));

// Libera o acesso da aplicação React (rodando em outra porta durante o desenvolvimento) à API.
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontEnd", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Garante que o banco de dados e as tabelas existam ao iniciar a aplicação,
// sem a necessidade de rodar migrations manualmente.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// ---------------------------------------------------------------------
// Pipeline HTTP
// ---------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontEnd");
app.UseAuthorization();
app.MapControllers();

app.Run();
