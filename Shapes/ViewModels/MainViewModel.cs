using CommunityToolkit.Mvvm.ComponentModel;

namespace Shapes.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase content;

    public MainViewModel()
    {
        Content = new GreatViewModel();
    }
}
