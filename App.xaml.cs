using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using Assignment11._1.Data;

namespace Assignment11._1
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private ServiceProvider serviceProvider;

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            services.AddDbContext<BookContext>(options =>
            {
                options.UseSqlite("Data Source=books.db");
            }
            );
            services.AddSingleton<MainWindow>();
            services.AddSingleton<Services.ICRUD, Services.CRUD>();// interface, implementation
            serviceProvider = services.BuildServiceProvider();
        }

        private void OnStartup(object sender, StartupEventArgs e)
        {
            //base.OnStartup(e);
            var mainWindow = serviceProvider.GetService<MainWindow>();
            mainWindow.Show();
            
        }
    }

}
