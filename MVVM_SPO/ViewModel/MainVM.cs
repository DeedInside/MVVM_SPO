using MVVM_SPO.Model;
using MVVM_SPO.View;
using System.Windows.Controls;

namespace MVVM_SPO.ViewModel
{
    public class MainVM
    {
        public UserControl SelectedControl { get; set; }
        public MainVM(User user) 
        {
            if(user.Role.Name == "admin")
            {
                AdminControl control = new AdminControl();
                SelectedControl = control;
            }
            else if(user.Role.Name == "manager")
            {
                MenegerControl control = new MenegerControl(); 
                SelectedControl = control;
            }
            else if (user.Role.Name == "user")
            {
                MenegerControl control = new MenegerControl();
                SelectedControl = control;
            }
        }
    }
}
