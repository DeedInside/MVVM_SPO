using MVVM_SPO.Model;
using MVVM_SPO.ViewModel;
using System.Linq.Expressions;
using System.Windows;

namespace MVVM_SPO.View
{

    public partial class AutorizationWindow : Window
    {
        public User AuthUser { get; set; } = null;
        public AutorizationWindow()
        {
            InitializeComponent();
            AutorizationVM vm = new AutorizationVM();
            vm.EventAuthUser += EventAuthUser;
            DataContext = vm;
        }

        public void EventAuthUser(object sender, EventArgs e)
        {
            if(sender is User user)
            {
                AuthUser = user;
                DialogResult = true;
            }
            else
            {
                throw new Exception("Пользователь был null");
            }
        }
    }
}
