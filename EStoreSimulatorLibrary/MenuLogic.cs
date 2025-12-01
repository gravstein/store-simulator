using EStoreSimulatorLibrary.Models;
using System.Runtime.InteropServices;
using System.Text;

namespace EStoreSimulatorLibrary
{
    public static class MenuLogic
    {
        public static string FormatCategory(string category)
        {
            StringBuilder categoryFormatted = new StringBuilder();

            for (global::System.Int32 i = 0; i < category.Length; i++)
            {
                if (i != 0 && Char.IsUpper(category[i]))
                {
                    categoryFormatted.Append($" {category[i]}");
                }
                else
                {
                    categoryFormatted.Append($"{category[i]}");
                }
            }

            return categoryFormatted.ToString();
        }

        public static void MakeProductMenu( MenuModel menu, [Optional] List<ProductModel> products, [Optional] Categories category)
        {
            int subMenuId = 1;

            AddSubMenu(menu, SubMenusType.Blank, $"{category}");

            if (menu.Products.Count == 0 && products != null)
            {
                foreach (ProductModel product in products)
                {
                    if (category == product.Category)
                    {
                        menu.Products.Add(product);
                        AddSubMenu(menu, SubMenusType.Product, product.Name, subMenuId, category, product);
                        subMenuId++;
                    }
                }
            } 
            else
            {
                foreach (ProductModel product in menu.Products)
                {
                    AddSubMenu(menu, SubMenusType.Product, product.Name, subMenuId, category, product);
                    subMenuId++;
                }
            }


            AddSubMenu(menu, SubMenusType.Blank); // blank

            AddSubMenu(menu, SubMenusType.SortProducts, "Sort", subMenuId);
            subMenuId++;
            AddSubMenu(menu, SubMenusType.Back, "Back", subMenuId);
        }
        public static void MakeMainMenu(MenuModel menu)
        {
            int subMenuId = 1;

            foreach (string category in Enum.GetNames(typeof(Categories)))
            {
                string categoryFormatted = MenuLogic.FormatCategory(category);

                AddSubMenu(menu, SubMenusType.Category, categoryFormatted, subMenuId, (Categories)Enum.Parse(typeof(Categories), category));
                subMenuId++;
            }

            AddSubMenu(menu, SubMenusType.Blank); // blank

            AddSubMenu(menu, SubMenusType.FindProduct, "Find product by name", subMenuId);
            subMenuId++;
            AddSubMenu(menu, SubMenusType.EndShopping, "End shopping and go to payment", subMenuId);
            subMenuId++;
            AddSubMenu(menu, SubMenusType.Exit, "Leave the store", subMenuId);
        }
        public static void MakeEndingMenu(MenuModel menu)
        {
            int subMenuId = 1;

            AddSubMenu(menu, SubMenusType.DeleteProduct, "Remove product", subMenuId);
            subMenuId++;
            AddSubMenu(menu, SubMenusType.Back, "Back", subMenuId);
            subMenuId++;
            AddSubMenu(menu, SubMenusType.GoToPayment, "Go to payment", subMenuId);
        }
        public static void MakeDeletingMenu(MenuModel menu, ShopingCartModel cart)
        {
            int subMenuId = 1;

            foreach (ProductModel product in cart.Products)
            {
                menu.Products.Add(product);
                AddSubMenu(menu, SubMenusType.ProductToDelete, product.Name, subMenuId, product.Category, product);
                subMenuId++;
            }

            AddSubMenu(menu, SubMenusType.Blank); // blank

            AddSubMenu(menu, SubMenusType.Back, "Back", subMenuId);
        }
        public static void AddSubMenu(MenuModel menu, SubMenusType subMenuType, [Optional] string name, [Optional] int subMenuId, [Optional] Categories category, [Optional] ProductModel product)
        {
            SubMenuModel subMenu = new SubMenuModel();
            
            subMenu.Id = subMenuId;
            subMenu.Name = name;
            subMenu.Category = category;
            subMenu.SubMenuType = subMenuType;
            subMenu.Product = product;

            menu.SubMenues.Add(subMenu);
        }

        public static SubMenuModel CheckForSubmenu(MenuModel menu, int choice)
        {
            SubMenuModel nullSubMenu = new SubMenuModel();

            foreach (SubMenuModel sm in menu.SubMenues)
            {
                if (choice == sm.Id &&
                    !(choice == 0 || choice < 0 || choice > menu.SubMenues.Count))
                {
                    return sm;
                }
            }

            return nullSubMenu;
        }
        
    }
}
