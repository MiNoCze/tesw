using CoreClassLibrary.DbContexts;
using CoreClassLibrary.Services;
using CoreClassLibrary.Fasade;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;

namespace TeswWpfApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost host;

        public App()
        {
            // Nastavení makra |DataDirectory| na aktuální složku aplikace.
            AppDomain.CurrentDomain.SetData("DataDirectory", AppContext.BaseDirectory);

            host = Host.CreateDefaultBuilder()
                .ConfigureAppConfiguration((context, builder) =>
                {
                    builder.SetBasePath(AppContext.BaseDirectory);
                    builder.AddJsonFile("appsettings.json", optional: false);
                })
                .ConfigureServices((context, services) =>
                {
                    var connectionString = context.Configuration.GetConnectionString("DefaultConnection");

                    services.AddDbContext<ProdejDbContext>(options =>
                        options.UseSqlServer(connectionString));

                    services.AddScoped<CoreApi, CoreService>();
                    services.AddTransient<MainWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await host.StartAsync();

            // AUTOMATICKÁ MIGRACE: Vytvoří lokální DB soubor a tabulky ihned po stažení z gitu a spuštění.
            using (var scope = host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ProdejDbContext>();
                var connectionString = dbContext.Database.GetDbConnection().ConnectionString;
                System.Diagnostics.Debug.WriteLine(connectionString);
                await dbContext.Database.MigrateAsync();
            }

            var mainWindow = host.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (host) await host.StopAsync();
            base.OnExit(e);
        }
    }

}
