using Microsoft.Win32;
using MVVM_SPO.Model;
using System.IO;
using System.Windows;

namespace MVVM_SPO.View
{
    public partial class AddProductWindow : Window
    {
        public Product NewProduct { get; set; } = new ();
        public AddProductWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private RelayCommand saveCommand;
        public RelayCommand SaveCommand
        {
            get
            {
                return saveCommand ??
                  (saveCommand = new RelayCommand(obj =>
                  {
                      if(!string.IsNullOrWhiteSpace(NewProduct.Name) &&
                          !string.IsNullOrWhiteSpace(NewProduct.ImagePath) &&
                          NewProduct.Price > 0 &&
                          NewProduct.Count >= 0)
                      {
                          DialogResult = true;
                      }
                      else
                      {
                          MessageBox.Show("Заполните все поля");
                      }
                  }));
            }
        }
        private RelayCommand closeCommand;
        public RelayCommand CloseCommand
        {
            get
            {
                return closeCommand ??
                  (closeCommand = new RelayCommand(obj =>
                  {
                      DialogResult = false;
                  }));
            }
        }
        private RelayCommand addImageCommand;
        public RelayCommand AddImageCommand
        {
            get
            {
                return addImageCommand ??
                  (addImageCommand = new RelayCommand(obj =>
                  {
                      OpenFileDialog openFile = new();

                      if(openFile.ShowDialog() == true)
                      {
                          NewProduct.ImagePath = openFile.SafeFileName;
                          File.Copy(openFile.FileName, Path.Combine("Source", "Images", NewProduct.ImagePath), true);
                      }
                  }));
            }
        }
    }
}
