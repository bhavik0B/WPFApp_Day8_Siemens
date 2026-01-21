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
using WpfApp_Day08_Siemens.Models;

namespace WpfApp_Day08_Siemens
{
    /// <summary>
    /// Interaction logic for _04ProductDML.xaml
    /// </summary>
    public partial class _04ProductDML : Window
    {
        IProductService productService;
        ObservableCollection<Product> productCollection;
        DBOPeration dBOperation;
        public _04ProductDML()
        {
            InitializeComponent();
            productService = new ProductService();
            productCollection = new ObservableCollection<Product>();
        }
        private void maingrid_Loaded(object sender, RoutedEventArgs e)
        {
            productCollection = productService.GetProducts();
            lstItems.DataContext = productCollection;
            btnSave.IsEnabled = false;
        }

        private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            maingrid.DataContext = lstItems.SelectedValue as Product;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            productCollection.Add(new Product()); //add empty record
            lstItems.SelectedIndex = productCollection.Count - 1; //select the newly added record
            txtProdid.Focus();
            btnSave.IsEnabled = true;
            btnAdd.IsEnabled = false;
            dBOperation= DBOPeration.Add;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dBOperation == DBOPeration.Add)  //flag ==1
                {
                    Product newProduct = lstItems.SelectedItem as Product;
                    productService.AddProduct(newProduct);
                    MessageBox.Show("Record Inserted");

                }

                if (dBOperation == DBOPeration.Edit)
                {
                    Product modifyedProduct = lstItems.SelectedItem as Product;
                    productService.UpdateProduct(modifyedProduct);
                    MessageBox.Show("Record Modified");

                }

                if (dBOperation == DBOPeration.Delete)
                {
                    Product product = lstItems.SelectedItem as Product;
                    productService.DeleteProduct(product);
                    MessageBox.Show("Record removed");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnSave.IsEnabled = false;
                btnAdd.IsEnabled = true;
                btnEdit.IsEnabled = true;
                btnDelete.IsEnabled = true;

                productCollection = productService.GetProducts();
                lstItems.DataContext = productCollection;
            }

        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dBOperation = DBOPeration.Edit;
            btnSave.IsEnabled = true;
            btnAdd.IsEnabled = false;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dBOperation = DBOPeration.Delete;
            btnSave.IsEnabled = true;
            //btnAdd.IsEnabled = false;
            btnDelete.IsEnabled = false;
        }
    }
    public enum DBOPeration
    {
        Add=1,Edit=2,Delete=3
    }

}
