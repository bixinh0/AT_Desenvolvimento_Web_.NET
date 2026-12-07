using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Models.Events;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);

// Exercício 9: registro do contexto no container de injeção de dependência
// A string de conexão fica no appsettings.json com o mesmo nome do contexto
var connectionString = builder.Configuration.GetConnectionString("AgenciaTurismoContext") ?? throw new InvalidOperationException("Connection string 'AgenciaTurismoContext' not found.");
builder.Services.AddDbContext<AgenciaTurismoContext>(options => options.UseSqlServer(connectionString));

// Cultura pt-BR: datas dd/MM/yyyy e decimais com vírgula
var culture = new CultureInfo("pt-BR");
builder.Services.Configure<RequestLocalizationOptions>(options => {
    options.DefaultRequestCulture = new RequestCulture(culture);
    options.SupportedCultures = new[] { culture };
    options.SupportedUICultures = new[] { culture };
});

// Exercício 4: delegate que trata o evento CapacityReached e registra o alerta no console
// A inscrição é feita uma única vez, quando a aplicação inicia
EventHandler<CapacityReachedEventArgs> alertaCapacidade = (sender, e) => {
    string mensagem = $"[ALERTA] Pacote {e.PacoteTuristicoId} - {e.Titulo}: {e.ParticipantesSolicitados} participante(s) para capacidade máxima de {e.CapacidadeMaxima}";
    Console.WriteLine(mensagem);
    // Também guarda em memória para aparecer na página de Logs
    LogService.LogToMemory(mensagem);
};
Reserva.CapacityReached += alertaCapacidade;

// Exercício 12: autenticação por cookie (login e senha fixos na página Login)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => {
        // Usuário não autenticado que acessar uma página com [Authorize] é enviado para o Login
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });
builder.Services.AddAuthorization();

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

app.UseRequestLocalization();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

// Serve os arquivos do wwwroot, inclusive os criados em tempo de execução (wwwroot/files)
app.UseStaticFiles();

app.UseRouting();

// Exercício 12: UseAuthentication deve vir antes de UseAuthorization
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();