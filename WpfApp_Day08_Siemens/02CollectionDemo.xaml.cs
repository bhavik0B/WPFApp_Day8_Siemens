using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp_Day08_Siemens
{
    /// <summary>
    /// Interaction logic for _02CollectionDemo.xaml
    /// </summary>
    public partial class _02CollectionDemo : Window
    {
        //List<ProductInfo> productList;
        ObservableCollection<ProductInfo> productList;
        public _02CollectionDemo()
        {
            InitializeComponent();
            productList = new ObservableCollection<ProductInfo>()
            {
                new ProductInfo(){ ProductId=101, ProductName="Laptop", ProductPrice=80000 },
                new ProductInfo(){ ProductId=102, ProductName="Tablet", ProductPrice=30000 },
                new ProductInfo(){ ProductId=103, ProductName="SmartPhone", ProductPrice=50000 },
                new ProductInfo(){ ProductId=104, ProductName="Desktop", ProductPrice=60000 },
                new ProductInfo(){ ProductId=105, ProductName="SmartWatch", ProductPrice=20000 },
            };
            datagridProducts.ItemsSource = productList;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            ProductInfo productInfo = new ProductInfo();
            productInfo.ProductId = Convert.ToInt32(txtId.Text);
            productInfo.ProductName = txtName.Text;
            productInfo.ProductPrice = Convert.ToDouble(txtPrice.Text);
            productList.Add(productInfo);
        }
    }
}
