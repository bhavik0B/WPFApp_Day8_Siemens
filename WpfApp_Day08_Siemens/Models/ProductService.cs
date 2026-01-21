using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp_Day08_Siemens.Models
{
    public interface IProductService
    {
        // writeb aa mewthod which returns all product table rows
        // return type should be List<Product> method name GetAllProducts parameters
        ObservableCollection<Product> GetProducts();
        // write a method for writing products into product table
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);

    }
    public class  ProductService: IProductService
    {
        NorthwindEntities db;
        public ProductService()
        {
            db=new NorthwindEntities();
        }
        public ObservableCollection<Product> GetProducts()
        {
            db = new NorthwindEntities();
            var products = db.Products.OrderBy(p=>p.ProductID).ToList();
            return new ObservableCollection<Product>(products);
        }

        public void AddProduct(Product product)
        {
            db.Products.Add(product); // add new product in memory
            db.SaveChanges(); // commit the changes to database
        }
        public void UpdateProduct(Product product)
        {
            Product searchproduct = db.Products.SingleOrDefault(p => p.ProductID == product.ProductID);
            if (searchproduct != null)
            {
                db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void DeleteProduct(Product product)
        {
            db.Products.Remove(product);
            db.SaveChanges();

        }


    }
}
