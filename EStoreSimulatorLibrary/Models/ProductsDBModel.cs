using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EStoreSimulatorLibrary.Models
{
    public class ProductsDBModel
    {
        public readonly string _filePath = @"..\..\..\..\..\EStoreSimulator\Products.json";

        public List<ProductModel> Products { get; set; }
    }
}

