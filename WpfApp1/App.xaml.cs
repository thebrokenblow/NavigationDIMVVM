using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using WpfApp1.ViewModel.Pages;
using WpfApp1.ViewModel.Navigation;

namespace WpfApp1;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{

    private readonly ServiceProvider _serviceProvider;
    public App()
    {
        var serviceCollection = new ServiceCollection();

        serviceCollection.AddSingleton<AboutViewModel>();
        serviceCollection.AddSingleton<HomeViewModel>();

        _serviceProvider = serviceCollection.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        var mainWindow = new MainWindow
        {
            DataContext = new MainViewModel(new NavigationViewModel(_serviceProvider))
        };

        mainWindow.Show();
        base.OnStartup(e);
    }
}