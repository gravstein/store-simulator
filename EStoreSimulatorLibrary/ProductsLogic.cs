using EStoreSimulatorLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary
{
    public static class ProductsLogic
    {
        public static MenuModel SortProducts(MenuModel menu, SortParams param)
        {
            MenuModel sortedMenu = new MenuModel();

            switch (param)
            {
                case SortParams.ByAlph:
                    sortedMenu.Products = menu.Products.OrderBy(x => x.Name).ToList();
                    break;
                case SortParams.ByReverseAlph:
                    sortedMenu.Products = menu.Products.OrderBy(x => x.Name).Reverse().ToList();
                    break;
                case SortParams.CheapToPricey:
                    sortedMenu.Products = menu.Products.OrderBy(x => x.Price).ToList();
                    break;
                case SortParams.PriceyToCheap:
                    sortedMenu.Products = menu.Products.OrderBy(x => x.Price).Reverse().ToList();
                    break;
            }

            MenuLogic.MakeProductMenu(sortedMenu);

            return sortedMenu;
        }
        public static MenuModel FindProduct(ProductsDBModel products, string? keyWord)
        {
            MenuModel sortedMenu = new MenuModel();

            sortedMenu.Products = products.Products.Where(x => x.Name.ToLower().Contains(keyWord.ToLower())).ToList();

            MenuLogic.MakeProductMenu(sortedMenu);

            return sortedMenu;
        }

        public static List<ProductModel> LoadProducts(string _filePath)
        {

            if (!File.Exists(_filePath))
                return new List<ProductModel>();

            string json = File.ReadAllText(_filePath);

            var options = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() }
            };

            return JsonSerializer.Deserialize<List<ProductModel>>(json, options).OrderBy(x => x.Quantity).Reverse().ToList() ?? new List<ProductModel>(); // SORT BY STOCK
        }
        public static void SaveProducts(List<ProductModel> products, string _filePath)
        {
            string json = JsonSerializer.Serialize(products, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }

    }
}
