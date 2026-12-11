using System;
using System.Collections.Generic;
using System.Text;

namespace zaddom
{
    internal class VisitRestaurantCommand : IVisitTouristAttraction
    {
        private Restaurant restaurant;
        private string dish;
        private int portions;

        public VisitRestaurantCommand(Restaurant _restaurant, string _dish, int _portions)
        {
            restaurant = _restaurant;
            dish = _dish;
            portions = _portions;
        }

        public void Visit()
        {
            restaurant.OrderDish(dish, portions);
        }
    }
}
