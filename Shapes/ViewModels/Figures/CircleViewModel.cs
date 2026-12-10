using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Shapes.ViewModels.Figures
{
    public partial class CircleViewModel : AbstractShapeViewModel
    {
        [ObservableProperty]
        private double diameter;

        public CircleViewModel()
            :base("Круг")
        {
            Diameter = 200;
        }
    }
}
