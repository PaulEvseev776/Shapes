using CommunityToolkit.Mvvm.ComponentModel;

namespace Shapes.ViewModels;

public abstract partial class ViewModelBase : ObservableObject
{
    [ObservableProperty]
    private string name = "";
}
