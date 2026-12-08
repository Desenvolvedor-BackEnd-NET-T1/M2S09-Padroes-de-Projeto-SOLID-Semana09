// S08, aula 3. A API da Pizzaria Byte usando as regras
// limpas (projeto PizzariaByte.Regras). Swagger em /swagger.
using PizzariaByte.Regras;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// S09, aula 1. Um contador para a API toda:
// o contêiner cria na primeira vez e entrega
// o mesmo objeto em toda requisição.
builder.Services.AddSingleton<ContadorDePedidos>();

// S09, aula 3. Aqui (e só aqui) se escolhem as classes
// concretas. Cupom novo: a classe e uma linha a mais.
builder.Services.AddSingleton<ICupom, CupomDezPorCento>();
builder.Services.AddSingleton<ICupom, CupomMenosCinco>();
// Fez a prática 1? Registre o CupomNatal aqui.
builder.Services.AddSingleton<ICatalogoDeCupons,
    CatalogoDeCupons>();
builder.Services.AddSingleton<IFormaDeEntrega,
    EntregaPropria>();
builder.Services.AddScoped<CaixaService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
