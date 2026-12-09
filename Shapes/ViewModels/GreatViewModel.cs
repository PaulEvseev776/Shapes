using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

        private ViewModelBase emptyShape = new EmptyShapeViewModel();

        private ViewModelBase? selectedItem;

        public ViewModelBase? SelectedItem
        {
            get { return selectedItem; }
            set
            { if (SetProperty(ref selectedItem, value))
                {
                    Content.Content = value!;
                } 
            }
        }

        public ObservableCollection<ViewModelBase> Items { get; }

        public GreatViewModel()
        {
            Content = new ShapeViewModel(emptyShape);

            Items = new ObservableCollection<ViewModelBase>();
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
