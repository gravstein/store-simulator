using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public class SubMenuModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Categories Category { get; set; }
        public SubMenusType SubMenuType { get; set; }
        public ProductModel Product { get; set; }
    }
}
