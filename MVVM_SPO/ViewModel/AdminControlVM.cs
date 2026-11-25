using MVVM_SPO.Data;
using MVVM_SPO.Model;
using MVVM_SPO.View.Controls;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_SPO.ViewModel
{
    internal class AdminControlVM
    {
        //public ObservableCollection<Product> Products { get; set; }
        public List<UserControl> ItemsProduct { get; set; } = new();
        public AdminControlVM()
        {
            //Products = LocalDataContext.Products;
            ItemsProduct = InitItemsProdut(LocalDataContext.Products);
        }

        private List<UserControl> InitItemsProdut(ObservableCollection<Product> products)
        {
            List<UserControl> result = new();

            foreach (Product product in products)
            {
                result.Add(new ItemProductContol(product));
            }

            return result;
        }

        private RelayCommand addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                  (addCommand = new RelayCommand(obj =>
                  {
                      LocalDataContext.Products.Add(new Product()
                      {
                          Id = 3, Count = 100, Description = "description add", ImagePath="Source\\Images\\Default.png", Name="nameadd test", Price= 9999
                      });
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
                      var currentWindow = Application.Current.Windows
                        .OfType<Window>()
                        .FirstOrDefault(w => w.IsActive)
                        ?? Application.Current.MainWindow;
                      try
                      {

                          currentWindow.Visibility = Visibility.Hidden;
                          var newWindow = (Window)Activator.CreateInstance(currentWindow.GetType());

                          newWindow.Show();
                          currentWindow.Close();
                      }
                      catch
                      {
                          currentWindow.Close();
                      }
                  }));
            }
        }
    }
}
