using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public enum UnitsOfMeasurements
    {
        KG,
        Gram,
        Piece
    }
    public enum Categories
    {
        FruitsAndVegetables, 
        BreadAndBakedGoods, 
        MeatAndPoultry, 
        DairyProducts, 
        Grocery, 
        SweetsAndSnacks, 
        Beverages, 
        HouseholdGoodsAndSmallItems
    }
    public enum SubMenusType
    {
        Blank,
        Category,
        Product,
        FindProduct,
        EndShopping,
        Exit,
        Back,
        DeleteProduct,
        ProductToDelete,
        GoToPayment,
        SortProducts
    }
    public enum SortParams
    {
        ByAlph,
        ByReverseAlph,
        CheapToPricey,
        PriceyToCheap
    }
}
