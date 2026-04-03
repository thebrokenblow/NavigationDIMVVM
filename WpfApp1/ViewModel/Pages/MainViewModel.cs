using WpfApp1.Core;
using WpfApp1.ViewModel.Navigation;

namespace WpfApp1.ViewModel.Pages;

public class MainViewModel
{
    public RelayCommand NavigateToHome { get; }
    public RelayCommand NavigateToAbout { get; }

    public NavigationViewModel NavigationViewModel { get; }

    public MainViewModel(NavigationViewModel navigationViewModel)
    {
        NavigationViewModel = navigationViewModel;

        NavigateToHome = new((obj) => navigationViewModel.NavigateTo<HomeViewModel>());
        NavigateToAbout = new((obj) => navigationViewModel.NavigateTo<AboutViewModel>());

        NavigateToHome.Execute(null);
    }
}