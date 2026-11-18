using MVVM_SPO.Model;
using MVVM_SPO.View.Controls;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace MVVM_SPO.ViewModel
{
    public class AutorizationVM: INotifyPropertyChanged
    {
        public event EventHandler EventAuthUser;
        private UserControl selectedUserControl;
        public UserControl SelectUserControl 
        {
            get
            {
                return selectedUserControl;
            }
            set
            {
                selectedUserControl = value;
                OnPropertyChanged("SelectUserControl");
            }
        }
    
        public AutorizationVM() 
        {
            AutoControl auto = new AutoControl();
            auto.EventReg += SwapControl;
            auto.EventAuthUserControl += EventAuthUserControl;
            SelectUserControl = auto;
        }

        public void EventAuthUserControl(object sender, EventArgs e)
        {
            if(sender is User user)
            {
                if (user != null)
                {
                    EventAuthUser.Invoke(user,EventArgs.Empty);
                }
                else
                {
                    throw new Exception("User был null");
                }
            }
            else
            {
                throw new Exception("sender object не является типом класса User");
            }
        }

        private void SwapControl(object sender, EventArgs e)
        {
            if(sender is AutoControl auto)
            {
                auto.EventReg -= SwapControl;
                RegControl reg = new RegControl();
                reg.EventAuth += SwapControl;
                SelectUserControl = reg;
            }
            else if(sender is RegControl reg)
            {
                reg.EventAuth -= SwapControl;
                AutoControl auto1 = new AutoControl();
                auto1.EventReg += SwapControl;
                auto1.EventAuthUserControl += EventAuthUserControl;
                SelectUserControl = auto1;
            }
        }
        
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
