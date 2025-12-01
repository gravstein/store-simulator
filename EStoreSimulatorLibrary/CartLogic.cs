using EStoreSimulatorLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary
{
    public static class CartLogic
    {
        public static void AddToCart(ProductModel product, int quantity, ShopingCartModel cart)
        {
            product.Quantity -= quantity; // get rid of it in db

            bool isInCart = false;
            foreach (ProductModel prodInCart in cart.Products)
            {
                if (prodInCart.Name == product.Name) // if it IN the cart already
                {
                    prodInCart.Quantity += quantity;
                    isInCart = true;
                    break;
                }
            }

            if (!isInCart) // if its NOT IN the cart yet
            {
                ProductModel productToCart = new ProductModel();
                productToCart.Quantity = quantity;
                productToCart.Id = product.Id;
                productToCart.Name = product.Name;
                productToCart.Price = product.Price;
                productToCart.UnitsOfMeasurement = product.UnitsOfMeasurement;
                productToCart.Category = product.Category;

                cart.Products.Add(productToCart);
            } 
        }
        public static void DeleteFromCart(ProductModel product, int quantity, ShopingCartModel cart)
        {
            foreach (ProductModel prodInCart in cart.Products)
            {
                if (prodInCart.Name == product.Name) 
                {
                    if (quantity == product.Quantity)
                    {
                        cart.Products.Remove(product);
                        break;
                    }
                    else
                    {
                        prodInCart.Quantity -= quantity;
                    }
                }
            }
        }
    }
}
