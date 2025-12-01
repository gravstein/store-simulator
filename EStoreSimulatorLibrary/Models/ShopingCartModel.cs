using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public class ShopingCartModel
    {
        public List<ProductModel> Products { get; set; } = new List<ProductModel>();
        public int SummaryPrice {
            get 
            {
                int price = 0;

                foreach (ProductModel product in Products) {
                    price += product.Price*product.Quantity;
                }

                return price; 
            } 
        }
    }
}
