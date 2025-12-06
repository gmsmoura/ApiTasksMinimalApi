using ApiTasks;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

# region INJEÇÃO DE DEPENDÊNCIAS E CONFIGURAÇÕES

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TasksDb")); // Configura o DbContext para usar um banco de dados em memória chamado "TasksDb"
builder.Services.AddAutoMapper(typeof(TaskProfile));

# endregion

var app = builder.Build();

# region CONFIGURAÇÕES DO AMBIENTE DE DESENVOLVIMENTO

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

# endregion

app.MapTaskEndpoints(); // Mapeia os endpoints definidos na classe TasksEndpoints

# region UTILIZANDO MapGet PARA DEFINIR UM ENDPOINT SIMPLE CONSUMINDO UMA API EXTERNA

app.MapGet("/", () => "Welcome to the API Tasks application!");

app.MapGet("Phrases", async () =>
{
    var json = await new HttpClient().GetStringAsync("https://api.breakingbadquotes.xyz/v1/quotes"); // Faz uma requisição HTTP GET para a URL especificada e retorna a resposta como uma string assíncrona
    return Results.Content(json, "application/json");
});


app.MapGet("Phrases/Random", () =>
{
    var phrases = new[]
    {
        "The early bird catches the worm.",
        "A journey of a thousand miles begins with a single step.",
        "Fortune favors the bold.",
        "Actions speak louder than words.",
        "Every cloud has a silver lining."
    };
    var random = new Random(); // Instancia do gerador de números aleatórios 
    int index = random.Next(phrases.Length); // Gera um índice aleatório dentro do intervalo do array, função Next para gerar o número aleatório
    return phrases[index];
});

# endregion

app.Run();

# region DEFINIÇÃO DA ENTIDADE TaskItem E DO DbContext
public class TaskItem
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public bool IsCompleted { get; set; }
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<TaskItem> Tasks => Set<TaskItem>(); // DbSet para a entidade TaskItem e inicializa o DbSet usando o método Set<T>() do DbContext
}

#endregion