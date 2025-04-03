namespace TableTab.Models
{
    public class RestaurantsManager
    {
        List<Restaurant> restaurants = new List<Restaurant>();
        public void AddRestaurant(Restaurant restaurant)
        {
            restaurants.Add(restaurant);
        }
        public Restaurant FindRestaurantById(int id)
        {
            for (int i = 0; i < restaurants.Count; i++) 
            {
                if (restaurants[i].Id == id)
                {
                    return restaurants[i];
                }
            }
            return null;
        }
    }
}
