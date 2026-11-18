using MVVM_SPO.ViewModel;
using System.Windows;

namespace MVVM_SPO.View
{

    public partial class Main : Window
    {
        public Main()
        {
            AutorizationWindow autorization = new AutorizationWindow();

            if(autorization.ShowDialog() == true) 
            { 
                InitializeComponent();
                MainVM vm = new MainVM(autorization.AuthUser);
                DataContext = vm;
            }
            else
            {
                Close();
            }
        }
    }
}
