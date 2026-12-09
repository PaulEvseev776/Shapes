using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes.ViewModels
{
    public partial class GreatViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ShapeViewModel content;

        public GreatViewModel()
        {
            Content = new ShapeViewModel(new EmptyShapeViewModel());
        }
    }
}
