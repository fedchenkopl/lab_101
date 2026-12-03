using System;
using System.Collections.Generic;
using System.Text;

namespace lab_10.BD
{
    internal class Products
    {
        int Id { get; set; }
        string Article { get; set; }
        int NameId { get; set; }
        string Unit { get; set; }
        float Price { get; set; }
        int SupplierId { get; set; }
        int ManufacturerId { get; set; }
        int CategoryId { get; set; }
        float Discount { get; set; }
        float Count { get; set; }
        string Description { get; set; }
        string ImagePath { get; set; }
    }
}
