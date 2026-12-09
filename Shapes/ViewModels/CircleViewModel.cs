using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes.ViewModels
{
    public partial class CircleViewModel : ViewModelBase
    {
        [ObservableProperty]
        private double diameter;

        public CircleViewModel()
        {
            Name = "Круг";
            Diameter = 200;
        }
    }
}
