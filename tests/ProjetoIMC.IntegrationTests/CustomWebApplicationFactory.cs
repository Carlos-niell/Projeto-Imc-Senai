using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProjetoIMC.Web.Data;

namespace ProjetoIMC.IntegrationTests;

/// <summary>
/// Fábrica customizada de aplicação ASP.NET Core para testes de integração.
/// Substitui o banco SQLite em arquivo por um banco SQLite relacional em memória isolado por instância,
/// garantindo execução rápida, determinística e independente entre testes.
/// </summary>
public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public CustomWebApplicationFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ImcDbContext>>();
            services.RemoveAll<ImcDbContext>();

            services.AddDbContext<ImcDbContext>(options =>
                options.UseSqlite(_connection));

            using var scope = services.BuildServiceProvider().CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ImcDbContext>();
            db.Database.EnsureCreated();
        });
    }

    /// <summary>
    /// Executa uma consulta diretamente no ImcDbContext da aplicação de teste
    /// para validar o estado real persistido pelo Entity Framework Core.
    /// </summary>
    public async Task<T> ConsultarBancoAsync<T>(Func<ImcDbContext, Task<T>> consulta)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ImcDbContext>();
        return await consulta(db);
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
