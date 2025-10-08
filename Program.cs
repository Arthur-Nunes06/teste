using AtendimentoSystem.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Adiciona controladores MVC
builder.Services.AddControllersWithViews();

// 🔹 Configura o banco SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Configura autenticação com cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";           // Página de login
        options.AccessDeniedPath = "/Account/AcessoNegado"; // Página de acesso negado
        options.ExpireTimeSpan = TimeSpan.FromHours(8);  // Tempo de sessão (opcional)
        options.SlidingExpiration = true;               // Atualiza a expiração a cada acesso
    });

var app = builder.Build();

// 🔹 Configuração do pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔹 Adiciona autenticação e autorização
app.UseAuthentication();
app.UseAuthorization();

// 🔹 Rota padrão — começa pelo login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// 🔹 Garantir que o banco de dados SQL Server seja criado
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
