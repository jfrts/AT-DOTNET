using AT_DOTNET.Data;
using AT_DOTNET.Models;
using AT_DOTNET.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login";
        options.LogoutPath = "/Login";
        options.AccessDeniedPath = "/Login";
    });

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<NewDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("NewDbContext")));

builder.Services.AddScoped<DescontoService>();
builder.Services.AddSingleton<LogService>();
builder.Services.AddScoped<ReservaService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var newDbContext = scope.ServiceProvider.GetRequiredService<NewDbContext>();
    newDbContext.Database.EnsureCreated();

    var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();

    if (!dbContext.Clientes.Any())
    {
        var lisboa = new Destino { Nome = "Lisboa", Pais = "Portugal" };
        var madri = new Destino { Nome = "Madri", Pais = "Espanha" };
        dbContext.Destinos.AddRange(lisboa, madri);

        dbContext.PacotesTuristicos.Add(new PacoteTuristico
        {
            Titulo = "Tour Europa",
            DataInicio = DateTime.Today.AddDays(30),
            CapacidadeMaxima = 20,
            Preco = 8500m,
            Destinos = [lisboa, madri]
        });
        
        dbContext.PacotesTuristicos.Add(new PacoteTuristico
        {
            Titulo = "Tour Europa 2",
            DataInicio = DateTime.Today.AddDays(30),
            CapacidadeMaxima = 1,
            Preco = 6000m,
            Destinos = [lisboa, madri]
        });

        dbContext.Clientes.Add(new Cliente { Nome = "Ana Souza", Email = "ana@exemplo.com" });

        dbContext.SaveChanges();
    }
}

app.Run();