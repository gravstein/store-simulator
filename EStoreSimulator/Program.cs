using EStoreSimulatorLibrary;
using EStoreSimulatorLibrary.Models;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;

namespace EStoreSimulator
{
    internal static class Program
    {
        private static bool shopIsWorking = true;

        private static ProductsDBModel products = new ProductsDBModel();
        private static ShopingCartModel cart = new ShopingCartModel();
        private static MenuModel mainMenu = new MenuModel();

        private static string errorMessage = "Wrong input. Try again";

        static void Main(string[] args)
        {
            products.Products = ProductsLogic.LoadProducts(products._filePath);
            MenuLogic.MakeMainMenu(mainMenu);

            WelcomeMessage();
            Console.WriteLine();

            while (shopIsWorking)
            {
                Console.Clear();

                ShowCart();

                ShowMenu(mainMenu);

                ChooseMenu(mainMenu);
            }
        }

        private static void LoopAndTry(Action func) // wrapper 
        {
            while (true)
            {
                try
                {
                    func();
                    break;
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                    Console.WriteLine();
                }
                catch (Exception)
                {
                    Console.WriteLine(errorMessage);
                    Console.WriteLine();
                }
            }
        }

        private static bool ChooseMenu(MenuModel menu, [Optional] bool isLooping)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine();
                    Console.Write("Choose an option: ");
                    int choice = int.Parse(Console.ReadLine());

                    SubMenuModel subMenu = MenuLogic.CheckForSubmenu(menu, choice);

                    switch (subMenu.SubMenuType)
                    {
                        case SubMenusType.Exit:
                            shopIsWorking = false;
                            break;

                        case SubMenusType.Category:
                            Console.Clear();
                            ShowCategory(subMenu.Category);
                            break;

                        case SubMenusType.Product:
                            ShowAddingProduct(subMenu.Product);
                            break;

                        case SubMenusType.SortProducts:
                            ShowSorting(menu);
                            break;

                        case SubMenusType.FindProduct:
                            ShowSearching();
                            break;

                        case SubMenusType.EndShopping:
                            ShowEnding();
                            break;
                            
                        case SubMenusType.DeleteProduct:
                            ShowDeletingMenu();
                            break;

                        case SubMenusType.ProductToDelete:
                            ShowProductDeleting(subMenu.Product);
                            break;

                        case SubMenusType.GoToPayment:
                            ShowPayment();
                            isLooping = false; // break loop of menu before
                            break;

                        case SubMenusType.Back:
                            isLooping = false; // break loop of menu before
                            Console.Clear();
                            break;

                        default:
                            throw new ArgumentException("There no such option. Try again");
                    }
                    if (subMenu.SubMenuType != SubMenusType.Product) // not quit category menu when choose product
                    {
                        return isLooping;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception)
                {
                    Console.WriteLine(errorMessage);
                }
            }
        }

        private static void ShowPayment()
        {
            LoopAndTry(() =>
            {
                if (cart.Products.Count == 0)
                {
                    return;
                }

                string cardNumber = GetCardData(
                        "Type in your card number: ",
                        "That`s not a valid digits. Try again",
                        Regexs.CardNumbersRegex
                    );
                string expiryDate = GetCardData(
                        "Type in your card expiry date (MM/YY or MM/YYYY): ",
                        "That`s not a valid date. Try again",
                        Regexs.DateRegex
                    );
                string cvv = GetCardData(
                        "Type in your CVV: ",
                        "That`s not a valid CVV. Try again",
                        Regexs.CVVRegex
                    );
                string name = GetCardData(
                        "Type in your Surname Lastname: ",
                        "That`s not a valid name. Try again",
                        Regexs.CardHolderNameRegex
                    );

                if (cardNumber == "" || expiryDate == "" || cvv == "" || name == "")
                {
                    return; // break
                }

                Console.WriteLine("Payment succesfull. Thanks for using our store!");
                ProductsLogic.SaveProducts(products.Products, products._filePath);
                shopIsWorking = false;
            });
        }

        private static string GetCardData(string message, string errorMessage, Regex regex)
        {
            Console.Write(message);
            string data = Console.ReadLine();
            if (data == null || data.Length == 0 || data == "") return data;
            if (!CardValidator.ValidateByRegex(data, regex)) throw new ArgumentException(errorMessage);
            return data;
        }

        private static void ShowProductDeleting(ProductModel product)
        {
            LoopAndTry(() =>
            {
                Console.Write($"How many {product.Name} you want to delete: ");
                int quantity = int.Parse(Console.ReadLine());
                if (quantity > product.Quantity || quantity < 1)
                {
                    throw new ArgumentException("You don`t have so many! Please try less");
                }

                Console.WriteLine($"You`ll remove {quantity} of {product.Name} and save {quantity * product.Price}$");
                Console.Write("You sure? (y/n): ");
                string answr = Console.ReadLine();
                if (answr == null || answr.Length == 0 || answr == "")
                {
                    return;
                }

                if (answr.ToLower() == "yes" || answr.ToLower()[0] == 'y')
                {
                    CartLogic.DeleteFromCart(product, quantity, cart);
                    Console.Write("Product deleted!");
                    Console.WriteLine();
                }
            });
        }

        private static void ShowDeletingMenu()
        {
            Console.Clear();
            MenuModel menu = new MenuModel();
            MenuLogic.MakeDeletingMenu(menu, cart);

            ShowMenu(menu);
            ChooseMenu(menu);
        }

        private static void ShowEnding()
        {
            bool isEnding = true;

            while (isEnding)
            {
                Console.Clear();
                ShowCart();

                MenuModel menu = new MenuModel();
                MenuLogic.MakeEndingMenu(menu);

                ShowMenu(menu);
                isEnding = ChooseMenu(menu, isEnding);
            }
        }

        private static void ShowSearching()
        {
            LoopAndTry(() =>
            {
                Console.Write("Type in product to find: ");
                string keyWord = Console.ReadLine();
                if (keyWord == null || keyWord.Length == 0 || keyWord == "") return;

                MenuModel menu = ProductsLogic.FindProduct(products, keyWord);
                if (menu.Products.Count == 0)
                {
                    throw new ArgumentException("There no such products. Try again");
                }

                Console.Clear();
                ShowMenu(menu);
                ChooseMenu(menu);
            });
        }

        private static void ShowSorting(MenuModel menu)
        {
            LoopAndTry(() =>
            {
                Console.WriteLine("By which param you want to sort? ");
                Console.WriteLine("1 - By alphabet ");
                Console.WriteLine("2 - By reverse alphabet ");
                Console.WriteLine("3 - Cheap to Pricey ");
                Console.WriteLine("4 - Pricey to Cheap ");

                int param = int.Parse(Console.ReadLine());
                if (param > 4 || param < 1)
                {
                    throw new ArgumentException("There no such option. Try again");
                }
                Console.Clear();

                menu = ProductsLogic.SortProducts(menu, (SortParams)param - 1);
                ShowMenu(menu);
                ChooseMenu(menu);
            });
        }

        private static void ShowAddingProduct(ProductModel product)
        {
            LoopAndTry(() =>
            {
                Console.Write($"How many {product.Name}: ");
                int quantity = int.Parse(Console.ReadLine());
                if (quantity > product.Quantity || quantity < 1)
                {
                    throw new ArgumentException("Sorry we don`t have so many! Please try less");
                }

                Console.WriteLine($"That will be {product.Price * quantity}$");
                Console.Write("Add that to cart? (y/n): ");
                string answr = Console.ReadLine();
                if (answr == null || answr.Length == 0 || answr == "") return;

                if (answr.ToLower() == "yes" || answr.ToLower()[0] == 'y')
                {
                    CartLogic.AddToCart(product, quantity, cart);
                    Console.Write("Product added!");
                    Console.WriteLine();
                }
            });
        }

        private static void ShowCategory(Categories category)
        {
            MenuModel catMenu = new MenuModel();
            MenuLogic.MakeProductMenu(catMenu, products.Products, category);

            ShowMenu(catMenu);
            ChooseMenu(catMenu);
        }

        private static void ShowMenu(MenuModel menu)
        {
            foreach (SubMenuModel subMenu in menu.SubMenues)
            {
                if (subMenu.SubMenuType == SubMenusType.Blank)
                {
                    Console.WriteLine();
                }
                else if (subMenu.SubMenuType == SubMenusType.Product)
                {
                    Console.WriteLine("{0,-25} {1,-15} {2,-20}",
                        $"{subMenu.Id}. {subMenu.Product.Name}",
                        $"{subMenu.Product.Price}$ for {subMenu.Product.UnitsOfMeasurement}",
                        $"{subMenu.Product.Quantity} {subMenu.Product.UnitsOfMeasurement} in stock"
                    );
                }
                else if (subMenu.SubMenuType == SubMenusType.ProductToDelete)
                {
                    Console.WriteLine("{0,-25} {1,-15} {2,-20} {3,-15}",
                        $"{subMenu.Id}. {subMenu.Product.Name}",
                        $"{subMenu.Product.Quantity} {subMenu.Product.UnitsOfMeasurement}",
                        $"{subMenu.Product.Price}$ for {subMenu.Product.UnitsOfMeasurement}",
                        $"{subMenu.Product.Price*subMenu.Product.Quantity}$ in total"
                    );
                }
                else
                {
                    Console.WriteLine($"{subMenu.Id}. {subMenu.Name}");
                }
            }
        }

        private static void ShowCart() 
        {
            Console.WriteLine("Your cart right now: ");

            if (cart.Products.Count == 0)
            {
                Console.WriteLine("...Is empty!");
            } 
            else
            {
                foreach (ProductModel p in cart.Products)
                {
                    Console.WriteLine("{0,-25} {1,-15} {2,-20} {3,-15}",
                        p.Name,
                        $"{p.Quantity} {p.UnitsOfMeasurement}",
                        $"{p.Price}$ for {p.UnitsOfMeasurement}",
                        $"{p.Price*p.Quantity}$ in total"
                        );
                }
                Console.WriteLine();
                Console.WriteLine($"In total that will be: {cart.SummaryPrice}$");
            }
            Console.WriteLine();
        }

        private static void WelcomeMessage()
        {
            Console.WriteLine("Welcome to out 24/7 store \"BigButyCabbages\"!");
        }
    }
}
