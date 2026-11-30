using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Model.DataModels
{
    public class DishIngridient
    {
        public int Id { get; set; }
        public int DishId { get; set; }
        public Dish Dish { get; set; } = null!;

        public int IngridientId { get; set; }
        public Ingridient Ingridient { get; set; } = null!;

        public decimal Quantity { get; set; }

        public DishIngridient() { }

        public DishIngridient(Dish dish, Ingridient ingridient, decimal quantity)
        {
            Dish = dish;
            DishId = dish.Id; 
            Ingridient = ingridient;
            IngridientId = ingridient.Id; 
            Quantity = quantity;
        }
    }
}
