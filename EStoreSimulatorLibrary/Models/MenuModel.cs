using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public class MenuModel
    {
        public List<SubMenuModel> SubMenues { get; set; } = new List<SubMenuModel>();
        public List<ProductModel> Products { get; set; } = new List<ProductModel>();
    }
}
