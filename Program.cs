using Biblioteca.Configs;
using Bibloteca.Components;
using Bibloteca.Configs;
using Bibloteca.DAO;

var builder = WebApplication.CreateBuilder(args);

// Conexão com o MySQL e DAOs
builder.Services.AddScoped<Conexao>();
builder.Services.AddScoped<LivroDAO>();
builder.Services.AddScoped<EmprestimoDAO>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();