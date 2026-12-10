using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Shapes.ViewModels.Figures;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Shapes.ViewModels
{
    public partial class GreatViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ShapeViewModel content;

        private AbstractShapeViewModel emptyShape = new EmptyShapeViewModel();

        private AbstractShapeViewModel? selectedItem;

        public AbstractShapeViewModel? SelectedItem
        {
            get { return selectedItem; }
            set
            { if (SetProperty(ref selectedItem, value))
                {
                    Content.Content = value!;
                } 
            }
        }

        public ObservableCollection<AbstractShapeViewModel> Items { get; }

        public GreatViewModel()
        {
            Content = new ShapeViewModel(emptyShape);

            Items = new ObservableCollection<AbstractShapeViewModel>();
            Items.Add(new CircleViewModel());
            Items.Add(new TriangleViewModel());
        }

        [RelayCommand]
        public void Clear()
        {
            Content.Content = emptyShape;
            SelectedItem = null;
        }
    }
}
