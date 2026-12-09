using MVVM_SPO.Data;
using MVVM_SPO.Model;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_SPO.View.Controls
{
    public partial class RegControl : UserControl
    {
        ApplicationContext _context;
        public event EventHandler EventAuth;
        public string Login { get; set; }
        public string OnePassword { get; set; }
        public string TwoPassword { get; set; }
        public RegControl()
        {
            InitializeComponent();
            DataContext = this;
            _context = new ApplicationContext();
        }

        private RelayCommand exitCommand;
        public RelayCommand ExitCommand
        {
            get
            {
                return exitCommand ??
                  (exitCommand = new RelayCommand(obj =>
                  {
                      EventAuth.Invoke(this, EventArgs.Empty);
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
                      if (!string.IsNullOrWhiteSpace(Login) && !string.IsNullOrWhiteSpace(OnePassword)
                      && !string.IsNullOrWhiteSpace(OnePassword))
                      {
                          User? userLogin = _context.Users.FirstOrDefault(q => q.Login == Login);
                          if (userLogin == null)
                          {
                              if (OnePassword == TwoPassword)
                              {
                                  User newUser = new User()
                                  {
                                      Login = Login,
                                      Password = OnePassword,
                                      Role = _context.Roles.FirstOrDefault(q => q.Name == "user") ?? throw new Exception("Роль пользователя не найдена")
                                  };

                                  _context.Users.Add(newUser);
                                  _context.SaveChanges();
                                  
                                  EventAuth.Invoke(this, EventArgs.Empty);
                              }
                              else
                              {
                                  MessageBox.Show("Пароли не совпадают");
                              }
                          }
                          else
                          {
                              MessageBox.Show("Логин занят");
                          }
                      }
                      else
                      {
                          MessageBox.Show("Заполните все поля");
                      }
                  }));
            }
        }
    }
}
