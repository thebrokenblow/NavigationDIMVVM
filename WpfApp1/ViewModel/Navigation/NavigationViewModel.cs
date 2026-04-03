using Microsoft.Extensions.DependencyInjection;
using WpfApp1.Core;
using WpfApp1.ViewModel.Pages;

namespace WpfApp1.ViewModel.Navigation;

public class NavigationViewModel : BaseViewModel
{
    private BaseViewModel baseViewModel;
    public BaseViewModel BaseViewModel
    {
        get => baseViewModel;
        set
        {
            baseViewModel = value;
            OnPropertyChanged();
        }
    }

    private readonly ServiceProvider _serviceProvider;
    public NavigationViewModel(ServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<T>() where T : BaseViewModel
    {
        if (BaseViewModel is not T)
        {
            BaseViewModel = _serviceProvider.GetRequiredService<T>();
        }
    }
}