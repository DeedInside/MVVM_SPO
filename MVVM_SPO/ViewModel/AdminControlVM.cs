using MVVM_SPO.Data;
using MVVM_SPO.Model;
using MVVM_SPO.View;
using MVVM_SPO.View.Controls;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace MVVM_SPO.ViewModel
{
    internal class AdminControlVM: INotifyPropertyChanged
    {
        public ObservableCollection<Product> Products { get; set; }
        private List<UserControl> itemsProduct = new();
        public List<UserControl> ItemsProduct 
        {
            get
            {
                return itemsProduct;
            } 
            set 
            {
                itemsProduct = value; 
                OnPropertyChanged("ItemsProduct"); 
            } 
        }
        public AdminControlVM()
        {
            Products = LocalDataContext.Products;
            ItemsProduct = InitItemsProdut(Products);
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
                      AddProductWindow addProduct = new();
                      
                      if(addProduct.ShowDialog() == true)
                      {
                          LocalDataContext.Products.Add(addProduct.NewProduct);
                          ItemsProduct = InitItemsProdut(Products);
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

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
