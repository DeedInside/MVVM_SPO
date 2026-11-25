using MVVM_SPO.Model;
using System.Windows.Controls;

namespace MVVM_SPO.View.Controls
{
    public partial class ItemProductContol : UserControl
    {
        public string DecorTextCount { get; set; } = "None";
        public Product Product { get; set; }
        public ItemProductContol(Product product)
        {
            InitializeComponent();
            Product = product;
            if(product.Count == 0)
            {
                DecorTextCount = "Strikethrough";
            }

            DataContext = this;
        }
    }
}
