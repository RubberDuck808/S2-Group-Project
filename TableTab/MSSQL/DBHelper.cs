using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using TableTab.Models;

namespace TableTab.Data
{
    public class DBHelper
    {
        private readonly string _connection;
        public DBHelper(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("DefaultConnection");
        }

        public bool AddAccount(Account newAccount, string plainPassword) // placeholder
        {
            throw new NotImplementedException();
        }

        public Account GetAccountByEmail(string email) // placeholder
        {
            throw new NotImplementedException();
        }

        public List<object> GetMenuItemsWithQRCode(string qrcode)
        {
            List<object> result = new List<object>();
            RestaurantsManager restaurantManager = new RestaurantsManager();
            TableManager tableManager = new TableManager();
            MenuManager menuManager = new MenuManager();
            ItemManager itemManager = new ItemManager();
            IngredientManager ingredientManager = new IngredientManager();
            using (SqlConnection conn = new SqlConnection(_connection))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT r.id AS restaurant_id, r.name AS restaurant_name, r.location, r.contact, t.id AS table_id, t.qr_code, m.id AS menu_id, m.name AS menu_name, m.description AS menu_description, i.id AS item_id, i.menu_id as item_menu_id i.name AS item_name, i.description AS item_description, i.price, i.category, i.image_url, i.availability, i.calories, i.proteins, i.carbohydrates, i.fats, ing.id AS ingredient_id, ing.name AS ingredient_name, ing.quantity AS ingredient_quantity FROM Tables AS t JOIN Restaurants AS r ON t.restaurant_id = r.id JOIN Menus AS m ON r.id = m.restaurant_id JOIN Items AS i ON m.id = i.menu_id LEFT JOIN Item_Ingredients AS ii ON i.id = ii.item_id LEFT JOIN Ingredients AS ing ON ii.ingredient_id = ing.id WHERE t.qr_code = @QrCode;", conn);
                cmd.Parameters.AddWithValue("@QrCode", qrcode);
                using (var reader = cmd.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        Restaurant restaurant = new Restaurant((int)(reader.GetInt32(reader.GetOrdinal("restaurant_id"))), reader.GetString(reader.GetOrdinal("restaurant_name")), reader.GetString(reader.GetOrdinal("location")), reader.GetString(reader.GetOrdinal("contact")), new User()); // fix the paremeters, doesnt work if not specificed.
                        /*{
                            RestaurantId = reader.GetInt32(reader.GetOrdinal("restaurant_id")),
                            Name = reader.GetString(reader.GetOrdinal("restaurant_name")),
                            Location = reader.GetString(reader.GetOrdinal("location")),
                            Contact = reader.GetString(reader.GetOrdinal("contact"))
                        };*/
                        restaurantManager.AddRestaurant(restaurant);
                        Restaurant currRestaurant = restaurantManager.FindRestaurantById((int)(reader.GetInt32(reader.GetOrdinal("restaurant_id"))));
                        Table table = new Table((int)reader.GetInt32(reader.GetOrdinal("table_id")), currRestaurant, reader.GetString(reader.GetOrdinal("qr_code")));
                        /*{
                            TableId = reader.GetInt32(reader.GetOrdinal("table_id")),
                            QrCode = reader.GetString(reader.GetOrdinal("qr_code"))
                        };*/
                        tableManager.AddTable(table);
                        Menu menu = new Menu((int)reader.GetInt32(reader.GetOrdinal("menu_id")), restaurant, reader.GetString(reader.GetOrdinal("menu_name")), reader.GetString(reader.GetOrdinal("menu_description")));
                        /*{
                            MenuId = reader.GetInt32(reader.GetOrdinal("menu_id")),
                            Name = reader.GetString(reader.GetOrdinal("menu_name")),
                            Description = reader.GetString(reader.GetOrdinal("menu_description"))
                        };*/
                        menuManager.AddMenu(menu);

                        Ingredient ingredient = new Ingredient((int)reader.GetInt32(reader.GetOrdinal("ingredient_id")), restaurant, reader.GetString(reader.GetOrdinal("ingredient_name")),(double)reader.GetDecimal(reader.GetOrdinal("ingredient_quantity")));
                        /*{
                            IngredientId = reader.GetInt32(reader.GetOrdinal("ingredient_id")),
                            Name = reader.GetString(reader.GetOrdinal("ingredient_name")),
                            Quantity = reader.GetDecimal(reader.GetOrdinal("ingredient_quantity"))
                        };*/
                        ingredientManager.AddIngredient(ingredient);
                        Menu currMenu = menuManager.FindMenuById((int)reader.GetInt32(reader.GetOrdinal("item_menu_id")));
                        Item item = new Item((int)reader.GetInt32(reader.GetOrdinal("item_id")), currMenu, reader.GetString(reader.GetOrdinal("item_name")), reader.GetString(reader.GetOrdinal("item_description")), (double)reader.GetDecimal(reader.GetOrdinal("price")), reader.GetString(reader.GetOrdinal("category")), reader.GetString(reader.GetOrdinal("image_url")), (bool)reader.GetBoolean(reader.GetOrdinal("availability")),(double)reader.GetInt32(reader.GetOrdinal("calories")),(double)reader.GetInt32(reader.GetOrdinal("proteins")),(double)reader.GetInt32(reader.GetOrdinal("carbohydrates")),(double)reader.GetInt32(reader.GetOrdinal("fats")), new List<Ingredient>());
                        /*{
                            ItemId = reader.GetInt32(reader.GetOrdinal("item_id")),
                            Name = reader.GetString(reader.GetOrdinal("item_name")),
                            Description = reader.GetString(reader.GetOrdinal("item_description")),
                            Price = reader.GetDecimal(reader.GetOrdinal("price")),
                            Category = reader.GetString(reader.GetOrdinal("category")),
                            ImageUrl = reader.GetString(reader.GetOrdinal("image_url")),
                            Availability = reader.GetBoolean(reader.GetOrdinal("availability")),
                            Calories = reader.GetInt32(reader.GetOrdinal("calories")),
                            Proteins = reader.GetInt32(reader.GetOrdinal("proteins")),
                            Carbohydrates = reader.GetInt32(reader.GetOrdinal("carbohydrates")),
                            Fats = reader.GetInt32(reader.GetOrdinal("fats"))
                        };*/

                        

                        result.Add(new { Restaurant = restaurant, Table = table, Menu = menu, Item = item, Ingredient = ingredient });
                    }
                }
            }
            return result;
        }

        public Account GetMenuItemsWithQRCode() // PLACEHOLDER!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
        {
            throw new NotImplementedException();
        }
    }
}
