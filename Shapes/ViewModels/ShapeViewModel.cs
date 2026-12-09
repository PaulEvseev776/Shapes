using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes.ViewModels
{
    public partial class ShapeViewModel : ViewModelBase
    {
        [ObservableProperty]
        private AbstractShapeViewModel content;

        public ShapeViewModel(AbstractShapeViewModel content)
        {
            Content = content;
        }
    }
}
