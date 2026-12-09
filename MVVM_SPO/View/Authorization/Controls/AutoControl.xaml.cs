using MVVM_SPO.Data;
using MVVM_SPO.Model;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_SPO.View.Controls
{

    public partial class AutoControl : UserControl
    {
        private ApplicationContext _context;
        public string Login { get; set; } = "3";
        public string Password { get; set; } = "3";
        public event EventHandler EventReg;
        public event EventHandler EventAuthUserControl;
        public AutoControl()
        {
            InitializeComponent();
            DataContext = this;
            _context = new ApplicationContext();
        }
        private RelayCommand autorizationCommand;
        public RelayCommand AutorizationCommand
        {
            get
            {
                return autorizationCommand ??
                  (autorizationCommand = new RelayCommand(obj =>
                  {
                      if(!string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(Password))
                      {
                          User user = _context.Users.FirstOrDefault(q => q.Login == Login 
                          && q.Password == Password);
                          if(user != null)
                          {
                              EventAuthUserControl.Invoke(user,EventArgs.Empty);
                          }
                      }
                      else
                      {
                          MessageBox.Show("Заполните все поля");
                      }
                  }));
            }
        }
        private RelayCommand exitCommand;
        public RelayCommand ExitCommand
        {
            get
            {
                return exitCommand ??
                  (exitCommand = new RelayCommand(obj =>
                  {
                      //todo выход из приложения
                  }));
            }
        }
        private RelayCommand regCommand;
        public RelayCommand RegCommand
        {
            get
            {
                return regCommand ??
                  (regCommand = new RelayCommand(obj =>
                  {
                      EventReg.Invoke(this, EventArgs.Empty);
                  }));
            }
        }
    }
}
