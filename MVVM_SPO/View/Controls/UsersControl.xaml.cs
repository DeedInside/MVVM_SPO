using MVVM_SPO.ViewModel;
using System.Windows.Controls;

namespace MVVM_SPO.View
{
    public partial class UsersControl : UserControl
    {
        public UsersControl()
        {
            InitializeComponent();
            UsersControlVM vm = new UsersControlVM();
            DataContext = vm;
        }
    }
}
