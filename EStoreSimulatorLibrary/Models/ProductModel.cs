using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EStoreSimulatorLibrary.Models
{
    public class ProductModel
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        public int Quantity { get; set; }
        public int Price { get; set; }
        public UnitsOfMeasurements UnitsOfMeasurement { get; set; }
        public Categories Category { get; set; }
    }
}
