using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp_Day08_Siemens
{
    public class ProductInfo
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public double ProductPrice { get; set; }   

        public override string ToString()
        {
            return $"{ProductId} - {ProductName} - ${ProductPrice}";
        }
    }
}
