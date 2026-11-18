using MVVM_SPO.ViewModel;
using System.Windows.Controls;

namespace MVVM_SPO.View
{

    public partial class AdminControl : UserControl
    {
        public AdminControl()
        {
            InitializeComponent();
            AdminControlVM vm = new AdminControlVM();
            DataContext = vm;   
        }
    }
}
