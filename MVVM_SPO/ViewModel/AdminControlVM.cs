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
        ApplicationContext _context;
        public ObservableCollection<Product> Products { get; set; }
        private List<UserControl> itemsProduct = new();
        public ItemProductContol SelectedProduct { get; set; }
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
            _context = new ApplicationContext();
            Products = _context.Products.Local.ToObservableCollection();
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
                          _context.Products.Add(addProduct.NewProduct);
                          _context.SaveChanges();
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

        private RelayCommand removeCommand;
        public RelayCommand RemoveCommand
        {
            get
            {
                return removeCommand ??
                  (removeCommand = new RelayCommand(obj =>
                  {
                      if (SelectedProduct != null)
                      {
                          Product product = SelectedProduct.Product;

                          if (product != null)
                          {
                              _context.Products.Remove(product);
                              _context.SaveChanges();
                              ItemsProduct = InitItemsProdut(Products);
                          }
                          else
                          {
                              throw new Exception("карточка товара оказалась null");
                          }
                      }
                      else
                      {
                          MessageBox.Show("товар не выбран");
                      }
                  }));
            }
        }

        private RelayCommand edithCommand;
        public RelayCommand EdithCommand
        {
            get
            {
                return edithCommand ??
                  (edithCommand = new RelayCommand(obj =>
                  {
                    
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
