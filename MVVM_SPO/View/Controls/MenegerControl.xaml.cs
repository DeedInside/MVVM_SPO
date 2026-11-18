using MVVM_SPO.ViewModel;
using System.Windows.Controls;

namespace MVVM_SPO.View
{
    public partial class MenegerControl : UserControl
    {
        public MenegerControl()
        {
            InitializeComponent();
            MenegerControlVM vm = new MenegerControlVM();
            DataContext = vm;
        }
    }
}
