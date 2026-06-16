using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ML_2025.Data;
using ML_2025.Services;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeção do Entity Framework Core configurado para rodar em SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=CodeMentorIA.db"));

builder.Services.AddScoped<IAService>();

builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy => {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// Bloco auto-executável: Garante a existência do arquivo SQLite local e popula as regras da IA
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated(); // Cria o arquivo CodeMentorIA.db automaticamente se não existir

    if (!context.RegraSistema.Any())
    {
        context.RegraSistema.AddRange(
            new ML_2025.Models.RegraSistema { Linguagem = "SQL", PadraoErro = "select", PadraoCorreto = "from", Solucao = "Conforme o Slide 4, comandos SELECT exigem a cláusula FROM para indicar a tabela origem." },
            new ML_2025.Models.RegraSistema { Linguagem = "JavaScript", PadraoErro = "console", PadraoCorreto = "console.log", Solucao = "Revise o Slide 2: para exibir dados em JavaScript, utilize a estrutura correta console.log()." },
            new ML_2025.Models.RegraSistema { Linguagem = "Python", PadraoErro = "print(", PadraoCorreto = ")", Solucao = "Sintaxe incorreta baseada no Slide 1: Você abriu um 'print(' mas esqueceu de fechá-lo com ')'." },
            new ML_2025.Models.RegraSistema { Linguagem = "HTML", PadraoErro = "<div", PadraoCorreto = "</div>", Solucao = "Estrutura incompleta (Slide 7): Lembres-se de fechar as tags abertas criando o par </div>." }
        );
        context.SaveChanges();
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();