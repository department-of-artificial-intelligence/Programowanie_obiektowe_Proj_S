using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.DataModels
{
    public class StockItem
    {
        public int Id { get; set; }

        public int IngridientId { get; set; }
        public Ingridient Ingridient { get; set; } = null!;

        public decimal Quantity { get; set; }

        public StockItem() { }

        public StockItem(Ingridient ingridient, decimal quantity)
        {
            Ingridient = ingridient;
            IngridientId = ingridient.Id;
            Quantity = quantity;
        }

        public bool IsLowStock()
        {
            return Quantity < 10;
        }
    }
}
