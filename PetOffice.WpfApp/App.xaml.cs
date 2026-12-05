
using System.Windows;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PetOffice.Core.Persistence;
using PetOffice.WpfApp.Data;
using PetOffice.WpfApp.Services;
using PetOffice.WpfApp.Services.Storage;
using PetOffice.WpfApp.ViewModels;

namespace PetOffice.WpfApp
{
    public partial class App : Application
    {
        private ServiceProvider? serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Use EF Core by default, or ADO.NET when requested.
            bool useAdoNet = e.Args.Contains(
                "--ado",
                StringComparer.OrdinalIgnoreCase);

            ServiceCollection services = new();

            ConfigureServices(services, useAdoNet);

            serviceProvider = services.BuildServiceProvider();

            MainWindow = serviceProvider.GetRequiredService<MainWindow>();
            MainWindow.Show();
        }

        private static void ConfigureServices(
            IServiceCollection services,
            bool useAdoNet)
        {
            // Register the existing file-based storage implementations.
            services.AddKeyedSingleton<IWorldStorage, JsonWorldStorage>(
                "json");

            services.AddKeyedSingleton<IWorldStorage, XmlWorldStorage>(
                "xml");

            // Select the database implementation at application startup.
            if (useAdoNet)
            {
                services.AddKeyedSingleton<IWorldStorage, LocalDbWorldStorage>(
                    "localdb");

                services.AddSingleton(
                    new DatabaseStorageInfo("ADO.NET", "PetOfficeDb"));
            }
            else
            {
                // Register a factory instead of a long-lived DbContext.
                services.AddDbContextFactory<PetOfficeDbContext>(options =>
                    options.UseSqlServer(
                        DatabaseSettings.EfConnectionString));

                services.AddKeyedSingleton<IWorldStorage, EfCoreWorldStorage>(
                    "localdb");

                services.AddSingleton(
                    new DatabaseStorageInfo("EF Core", "PetOfficeEfDb"));
            }

            services.AddSingleton<IFileDialogService, WpfFileDialogService>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
