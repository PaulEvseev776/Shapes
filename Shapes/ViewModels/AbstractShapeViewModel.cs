using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes.ViewModels
{
    public abstract partial class AbstractShapeViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string name;

        public AbstractShapeViewModel(string name)
        {
            Name = name;
        }
    }
}
