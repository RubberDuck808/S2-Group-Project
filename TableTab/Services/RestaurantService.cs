using MSSQL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.AccountQuery;
using TableTab.Helpers;
using TableTab.Models;

namespace TableTab.Services
{
    public class RestaurantService
    {
        private readonly RestaurantDB _restaurantDB;


        public RestaurantService(RestaurantDB restaurantDB)
        {
            _restaurantDB = restaurantDB;
        }


        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            return await _restaurantDB.GetRestaurants();
        }
    }
}
