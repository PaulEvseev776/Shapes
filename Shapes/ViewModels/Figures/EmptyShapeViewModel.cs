using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Shapes.ViewModels.Figures
{
    public partial class EmptyShapeViewModel : AbstractShapeViewModel
    {
        public EmptyShapeViewModel()
            :base("")
        { }
    }
}
