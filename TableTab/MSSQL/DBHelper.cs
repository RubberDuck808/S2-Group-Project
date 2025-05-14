using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MSSQL;
using System.Data;
using System.Diagnostics;
using TableTab.Models;

namespace TableTab.Data
{
    public class DBHelper:IDBHelper
    {
        private readonly string _connection;
        private readonly ILogger<DBHelper> _logger; 

        // Constructor updated to accept ILogger
        public DBHelper(IConfiguration configuration, ILogger<DBHelper> logger)
        {
            ArgumentNullException.ThrowIfNull(configuration);
            ArgumentNullException.ThrowIfNull(logger); // Check logger

            _connection = configuration.GetConnectionString("DefaultConnection")
                          ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            _logger = logger; // Assign logger
        }


        public async Task<Table?> GetTableDataByQRCodeAsync(string qrcode)
        {
            Table? resultTable = null;
            Restaurant? currentRestaurant = null;
            var menus = new Dictionary<int, Menu>();
            var items = new Dictionary<int, Item>();

            // Start timer for duration loggingt
            var startTime = Stopwatch.GetTimestamp();
            _logger.LogInformation("Attempting to fetch data for QR Code: {QrCode}", qrcode); // Log start

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                await conn.OpenAsync();

                // SQL Query 
                string query = @"
                      SELECT
    r.id AS RestaurantId, r.name AS RestaurantName, r.location AS RestaurantLocation,
    r.contact AS RestaurantContact, r.owner_id AS RestaurantOwnerId,
    t.id AS TableId, t.qr_code AS TableQrCode,
    m.id AS MenuId, m.name AS MenuName, m.description AS MenuDescription,
    m.start_time AS MenuStartTime, m.end_time AS MenuEndTime,
    i.id AS ItemId, i.menu_id AS ItemMenuId, i.name AS ItemName,
    i.description AS ItemDescription, i.price AS ItemPrice, i.category AS ItemCategory,
    i.image_url AS ItemImageUrl, i.availability AS ItemAvailability, i.calories AS ItemCalories,
    i.proteins AS ItemProteins, i.carbohydrates AS ItemCarbohydrates, i.fats as ItemFats,
	i.milk as ItemMilk, i.eggs as ItemEggs, i.fish as ItemFish, i.peanuts as ItemPeanuts, i.wheat as ItemWheat,i.soybeans as ItemSoybeans,
    ing.id AS IngredientId, ing.name AS IngredientName, ing.quantity AS IngredientQuantity
FROM
    dbo.Tables AS t
INNER JOIN
    dbo.Restaurants AS r ON t.restaurant_id = r.id
INNER JOIN
    dbo.Menus AS m ON r.id = m.restaurant_id
INNER JOIN
    dbo.Items AS i ON m.id = i.menu_id
LEFT JOIN
    dbo.Item_Ingredients AS ii ON i.id = ii.item_id
LEFT JOIN
    dbo.Ingredients AS ing ON ii.ingredient_id = ing.id
WHERE
    t.unique_id_UUID = @QrCode
ORDER BY
    r.id, m.id, i.id, ing.id;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@QrCode", qrcode);

                    try
                    {
                        using (var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleResult))
                        {
                            if (!reader.HasRows)
                            {
                                _logger.LogWarning("No rows returned from database for QR Code: {QrCode}", qrcode);
                                return null; // QR code not found or no data in DB
                            }

                            int restIdOrd = reader.GetOrdinal("RestaurantId"); int restNameOrd = reader.GetOrdinal("RestaurantName");
                            int restLocOrd = reader.GetOrdinal("RestaurantLocation"); int restContOrd = reader.GetOrdinal("RestaurantContact");
                            int restOwnOrd = reader.GetOrdinal("RestaurantOwnerId"); int tabIdOrd = reader.GetOrdinal("TableId");
                            int tabQrOrd = reader.GetOrdinal("TableQrCode"); int menuIdOrd = reader.GetOrdinal("MenuId");
                            int menuNameOrd = reader.GetOrdinal("MenuName"); int menuDescOrd = reader.GetOrdinal("MenuDescription");
                            int menuStartOrd = reader.GetOrdinal("MenuStartTime"); int menuEndOrd = reader.GetOrdinal("MenuEndTime");
                            int itemIdOrd = reader.GetOrdinal("ItemId"); int itemMenuIdOrd = reader.GetOrdinal("ItemMenuId");
                            int itemNameOrd = reader.GetOrdinal("ItemName"); int itemDescOrd = reader.GetOrdinal("ItemDescription");
                            int itemPriceOrd = reader.GetOrdinal("ItemPrice"); int itemCatOrd = reader.GetOrdinal("ItemCategory"); // <-- Ordinal for Category
                            int itemImgOrd = reader.GetOrdinal("ItemImageUrl"); int itemAvailOrd = reader.GetOrdinal("ItemAvailability"); // <-- Ordinal for Availability
                            int itemCalOrd = reader.GetOrdinal("ItemCalories"); int itemProtOrd = reader.GetOrdinal("ItemProteins");
                            int itemCarbOrd = reader.GetOrdinal("ItemCarbohydrates"); int ingIdOrd = reader.GetOrdinal("IngredientId");
                            int ingNameOrd = reader.GetOrdinal("IngredientName"); int itemFatOrd = reader.GetOrdinal("ItemFats");
                            int ingQtyOrd = reader.GetOrdinal("IngredientQuantity");
                            int itemMilk = reader.GetOrdinal("ItemMilk"); int itemPeanuts = reader.GetOrdinal("ItemPeanuts");
                            int itemEggs = reader.GetOrdinal("ItemEggs"); int itemWheat = reader.GetOrdinal("ItemWheat");
                            int itemFish = reader.GetOrdinal("ItemFish"); int itemSoybeans = reader.GetOrdinal("ItemSoybeans");

                            while (await reader.ReadAsync())
                            {
                                // --- 1. Restaurant and Table ---
                                if (resultTable == null)
                                {
                                    int restaurantId = reader.GetInt32(restIdOrd);
                                    int? ownerId = await reader.IsDBNullAsync(restOwnOrd) ? null : reader.GetInt32(restOwnOrd);
                                    User placeholderOwner = new User();
                                    placeholderOwner.SetId(ownerId);
                                    currentRestaurant = new Restaurant(
                                        restaurantId, reader.GetString(restNameOrd), reader.GetString(restLocOrd),
                                        reader.GetString(restContOrd), placeholderOwner
                                    );
                                    resultTable = new Table(
                                        reader.GetInt32(tabIdOrd), currentRestaurant, reader.GetString(tabQrOrd)
                                    );
                                }
                                ArgumentNullException.ThrowIfNull(currentRestaurant, nameof(currentRestaurant));

                                // --- 2. Menu ---
                                int menuId = reader.GetInt32(menuIdOrd);
                                if (!menus.TryGetValue(menuId, out Menu? currentMenu))
                                {
                                    currentMenu = new Menu(
                                       menuId, currentRestaurant, reader.GetString(menuNameOrd),
                                       await reader.IsDBNullAsync(menuDescOrd) ? null : reader.GetString(menuDescOrd)
                                   // Add start/end time handling if needed (check IsDBNullAsync)
                                   // , await reader.IsDBNullAsync(menuStartOrd) ? (DateTime?)null : reader.GetDateTime(menuStartOrd)
                                   // , await reader.IsDBNullAsync(menuEndOrd) ? (DateTime?)null : reader.GetDateTime(menuEndOrd)
                                   );
                                    menus.Add(menuId, currentMenu);
                                    currentRestaurant.Menus ??= new List<Menu>();
                                    currentRestaurant.Menus.Add(currentMenu);
                                }
                                ArgumentNullException.ThrowIfNull(currentMenu, nameof(currentMenu));

                                // --- 3. Item ---
                                int itemId = reader.GetInt32(itemIdOrd);
                                if (!items.TryGetValue(itemId, out Item? currentItem))
                                {

                                    int? categoryId = await reader.IsDBNullAsync(itemCatOrd) ? (int?)null : reader.GetInt32(itemCatOrd);


                                    bool availability = reader.GetBoolean(itemAvailOrd);

                                    currentItem = new Item(
                                        itemId,
                                        currentMenu,
                                        reader.GetString(itemNameOrd),
                                        await reader.IsDBNullAsync(itemDescOrd) ? null : reader.GetString(itemDescOrd),
                                        (double)reader.GetDecimal(itemPriceOrd),
                                        categoryId,
                                        await reader.IsDBNullAsync(itemImgOrd) ? null : reader.GetString(itemImgOrd),
                                        availability,
                                        await reader.IsDBNullAsync(itemCalOrd) ? null : (double?)reader.GetDecimal(itemCalOrd),
                                        await reader.IsDBNullAsync(itemProtOrd) ? null : (double?)reader.GetDecimal(itemProtOrd),
                                        await reader.IsDBNullAsync(itemCarbOrd) ? null : (double?)reader.GetDecimal(itemCarbOrd),
                                        await reader.IsDBNullAsync(itemFatOrd) ? null : (double?)reader.GetDecimal(itemFatOrd),
                                        await reader.IsDBNullAsync(itemMilk) ? null : (bool?)reader.GetBoolean(itemMilk),
                                        await reader.IsDBNullAsync(itemEggs) ? null : (bool?)reader.GetBoolean(itemEggs),
                                        await reader.IsDBNullAsync(itemFish) ? null : (bool?)reader.GetBoolean(itemFish),
                                        await reader.IsDBNullAsync(itemPeanuts) ? null : (bool?)reader.GetBoolean(itemPeanuts),
                                        await reader.IsDBNullAsync(itemWheat) ? null : (bool?)reader.GetBoolean(itemWheat),
                                        await reader.IsDBNullAsync(itemSoybeans) ? null : (bool?)reader.GetBoolean(itemSoybeans),
                                        new List<Ingredient>()
                                    );
                                    items.Add(itemId, currentItem);
                                    currentMenu.Items ??= new List<Item>();
                                    currentMenu.Items.Add(currentItem);
                                }
                                ArgumentNullException.ThrowIfNull(currentItem, nameof(currentItem));

                                // --- 4. Ingredient ---
                                if (!await reader.IsDBNullAsync(ingIdOrd))
                                {
                                    int ingredientId = reader.GetInt32(ingIdOrd);
                                    if (currentItem.Ingredients?.Any(ing => ing.Id == ingredientId) != true)
                                    {
                                        Ingredient ingredient = new Ingredient(
                                            ingredientId,
                                            currentRestaurant,
                                            reader.GetString(ingNameOrd),
                                            (double)reader.GetDecimal(ingQtyOrd)
                                        );
                                        currentItem.Ingredients ??= new List<Ingredient>();
                                        currentItem.Ingredients.Add(ingredient);
                                    }
                                }
                            } // End while
                        } // End using reader

                        // **** LOGGING DATA ****
                        if (resultTable != null)
                        {
                            //LogSummaryData(qrcode, resultTable, startTime);
                            // Uncomment below for very verbose logs (use Debug/Trace level)
                            //LogDetailedData(qrcode, resultTable);
                        }
                        else
                        {
                            // This case should be rare now if !reader.HasRows is checked,
                            // but could happen if only NULL data somehow existed.
                            _logger.LogWarning("Data processing completed for QR Code {QrCode}, but no final Table object was constructed.", qrcode);
                        }
                        // **** END LOGGING DATA ****
                    }
                    catch (SqlException ex)
                    {
                        _logger.LogError(ex, "SQL Error fetching data for QR Code: {QrCode}. Error Number: {ErrorNumber}, State: {State}, Class: {Class}",
                            qrcode, ex.Number, ex.State, ex.Class);
                        throw;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Unexpected error processing data for QR Code: {QrCode}", qrcode);
                        throw;
                    }
                }
            }

            return resultTable;
        }


        public async Task<Table?> GetTableByQrCodeAsync(string qrCode)
        
        {
            if (string.IsNullOrWhiteSpace(qrCode))
            {
                _logger.LogWarning("GetTableByQrCodeAsync called with null or empty qrCode.");
                return null;
            }

            Table? table = null;
            // Updated SQL to include table_number
            // Also, ensure all columns you might need for the Table object are selected.
            // Based on your image, I'll select Id, qr_code (as the path), unique_id_UUID (as the actual QR code value), and table_number.
            // The original query selected restaurant_id and qr_code (path), but didn't use them in the Table object.
            // I'll adjust to what seems most logical for the Table object based on the original code's usage.
            string sql = "SELECT Id, qr_code, table_number, unique_id_UUID FROM dbo.Tables WHERE unique_id_UUID = @QrCodeToSearch";
            _logger.LogInformation("DBHelper.GetTableByQrCodeAsync: Attempting to fetch table with unique_id_UUID = {QrCodeToSearch}", qrCode);

            try
            {
                using (SqlConnection connection = new SqlConnection(_connection))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@QrCodeToSearch", qrCode);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                int tableId = reader.GetInt32(reader.GetOrdinal("Id"));
                                string dbUniqueIdUuidValue = reader.GetString(reader.GetOrdinal("unique_id_UUID"));
                                string tableNumber = reader.GetString(reader.GetOrdinal("table_number"));


                                table = new Table
                                {
                                    Id = tableId,
                                    QrCode = dbUniqueIdUuidValue, 
                                    TableNumber = tableNumber   
                                };
                                _logger.LogInformation("DBHelper.GetTableByQrCodeAsync: Found Table - ID: {TableId}, Unique ID UUID: {DbUniqueIdUuid}, Table Number: {TableNum}", table.Id, table.QrCode, table.TableNumber);
                            }
                            else
                            {
                                _logger.LogWarning("DBHelper.GetTableByQrCodeAsync: No table found for QR Code (unique_id_UUID): {QrCodeToSearch}", qrCode);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DBHelper.GetTableByQrCodeAsync: Error fetching table by QR code: {QrCodeToSearch}", qrCode);
                return null; // Return null on error as per original logic
            }
            return table;
        }


        // --- Helper Logging Methods ---

        public async Task<List<Menu>> GetMenuDataByRestaurantId(int restaurantId)
        {
            Restaurant? currentRestaurant = null;
            var menus = new Dictionary<int, Menu>();
            var items = new Dictionary<int, Item>();

            using (SqlConnection conn = new SqlConnection(_connection))
            {
                await conn.OpenAsync();

                // SQL Query 
                const string query = @"
                                        SELECT
    r.id AS RestaurantId, 
    m.id AS MenuId, m.name AS MenuName, m.description AS MenuDescription,
    i.id AS ItemId, i.menu_id AS ItemMenuId, i.name AS ItemName,
    i.description AS ItemDescription, i.price AS ItemPrice, i.category AS ItemCategory,
    i.image_url AS ItemImageUrl, i.availability AS ItemAvailability, i.calories AS ItemCalories,
    i.proteins AS ItemProteins, i.carbohydrates AS ItemCarbohydrates, i.fats as ItemFats,
	i.milk as ItemMilk, i.eggs as ItemEggs, i.fish as ItemFish, i.peanuts as ItemPeanuts, i.wheat as ItemWheat,i.soybeans as ItemSoybeans,
    ing.id AS IngredientId, ing.name AS IngredientName, ing.quantity AS IngredientQuantity
FROM
    dbo.Tables AS t
INNER JOIN
    dbo.Restaurants AS r ON t.restaurant_id = r.id
INNER JOIN
    dbo.Menus AS m ON r.id = m.restaurant_id
INNER JOIN
    dbo.Items AS i ON m.id = i.menu_id
LEFT JOIN
    dbo.Item_Ingredients AS ii ON i.id = ii.item_id
LEFT JOIN
    dbo.Ingredients AS ing ON ii.ingredient_id = ing.id
WHERE
    r.id = @RestaurantId
ORDER BY
    r.id, m.id, i.id, ing.id;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RestaurantId", restaurantId);



                    using (var reader = await cmd.ExecuteReaderAsync(CommandBehavior.SingleResult))
                    {
                        if (!reader.HasRows)
                        {
                            _logger.LogWarning("No rows returned from database for Restaurant ID: {RestaurantId}", restaurantId);
                            return null; // QR code not found or no data in DB
                        }
                        int restIdOrd = reader.GetOrdinal("RestaurantId");
                        int menuIdOrd = reader.GetOrdinal("MenuId");
                        int menuNameOrd = reader.GetOrdinal("MenuName"); int menuDescOrd = reader.GetOrdinal("MenuDescription");
                        int itemIdOrd = reader.GetOrdinal("ItemId"); int itemMenuIdOrd = reader.GetOrdinal("ItemMenuId");
                        int itemNameOrd = reader.GetOrdinal("ItemName"); int itemDescOrd = reader.GetOrdinal("ItemDescription");
                        int itemPriceOrd = reader.GetOrdinal("ItemPrice"); int itemCatOrd = reader.GetOrdinal("ItemCategory"); // <-- Ordinal for Category
                        int itemImgOrd = reader.GetOrdinal("ItemImageUrl"); int itemAvailOrd = reader.GetOrdinal("ItemAvailability"); // <-- Ordinal for Availability
                        int itemCalOrd = reader.GetOrdinal("ItemCalories"); int itemProtOrd = reader.GetOrdinal("ItemProteins");
                        int itemCarbOrd = reader.GetOrdinal("ItemCarbohydrates"); int ingIdOrd = reader.GetOrdinal("IngredientId");
                        int ingNameOrd = reader.GetOrdinal("IngredientName"); int itemFatOrd = reader.GetOrdinal("ItemFats");
                        int ingQtyOrd = reader.GetOrdinal("IngredientQuantity");
                        int itemMilk = reader.GetOrdinal("ItemMilk"); int itemPeanuts = reader.GetOrdinal("ItemPeanuts");
                        int itemEggs = reader.GetOrdinal("ItemEggs"); int itemWheat = reader.GetOrdinal("ItemWheat");
                        int itemFish = reader.GetOrdinal("ItemFish"); int itemSoybeans = reader.GetOrdinal("ItemSoybeans");

                        while (await reader.ReadAsync())
                        {
                            if (currentRestaurant == null)
                            {
                                int restaurantIdFromDb = restaurantId;
                                currentRestaurant = new Restaurant(
                                    restaurantIdFromDb
                                );
                            }
                            // --- Menu ---
                            int menuId = reader.GetInt32(menuIdOrd);
                            if (!menus.TryGetValue(menuId, out Menu? currentMenu))
                            {
                                currentMenu = new Menu(
                                   menuId, currentRestaurant, reader.GetString(menuNameOrd),
                                   await reader.IsDBNullAsync(menuDescOrd) ? null : reader.GetString(menuDescOrd)
                               // Add start/end time handling if needed (check IsDBNullAsync)
                               // , await reader.IsDBNullAsync(menuStartOrd) ? (DateTime?)null : reader.GetDateTime(menuStartOrd)
                               // , await reader.IsDBNullAsync(menuEndOrd) ? (DateTime?)null : reader.GetDateTime(menuEndOrd)
                               );
                                menus.Add(menuId, currentMenu);
                                currentRestaurant.Menus ??= new List<Menu>();
                                currentRestaurant.Menus.Add(currentMenu);
                            }
                            ArgumentNullException.ThrowIfNull(currentMenu, nameof(currentMenu));

                            // --- 3. Item ---
                            int itemId = reader.GetInt32(itemIdOrd);
                            if (!items.TryGetValue(itemId, out Item? currentItem))
                            {

                                int? categoryId = await reader.IsDBNullAsync(itemCatOrd) ? (int?)null : reader.GetInt32(itemCatOrd);


                                bool availability = reader.GetBoolean(itemAvailOrd);

                                currentItem = new Item(
                                    itemId,
                                    currentMenu,
                                    reader.GetString(itemNameOrd),
                                    await reader.IsDBNullAsync(itemDescOrd) ? null : reader.GetString(itemDescOrd),
                                    (double)reader.GetDecimal(itemPriceOrd),
                                    categoryId,
                                    await reader.IsDBNullAsync(itemImgOrd) ? null : reader.GetString(itemImgOrd),
                                    availability,
                                    await reader.IsDBNullAsync(itemCalOrd) ? null : (double?)reader.GetDecimal(itemCalOrd),
                                    await reader.IsDBNullAsync(itemProtOrd) ? null : (double?)reader.GetDecimal(itemProtOrd),
                                    await reader.IsDBNullAsync(itemCarbOrd) ? null : (double?)reader.GetDecimal(itemCarbOrd),
                                    await reader.IsDBNullAsync(itemFatOrd) ? null : (double?)reader.GetDecimal(itemFatOrd),
                                    await reader.IsDBNullAsync(itemMilk) ? null : (bool?)reader.GetBoolean(itemMilk),
                                    await reader.IsDBNullAsync(itemEggs) ? null : (bool?)reader.GetBoolean(itemEggs),
                                    await reader.IsDBNullAsync(itemFish) ? null : (bool?)reader.GetBoolean(itemFish),
                                    await reader.IsDBNullAsync(itemPeanuts) ? null : (bool?)reader.GetBoolean(itemPeanuts),
                                    await reader.IsDBNullAsync(itemWheat) ? null : (bool?)reader.GetBoolean(itemWheat),
                                    await reader.IsDBNullAsync(itemSoybeans) ? null : (bool?)reader.GetBoolean(itemSoybeans),
                                    new List<Ingredient>()
                                );
                                items.Add(itemId, currentItem);
                                currentMenu.Items ??= new List<Item>();
                                currentMenu.Items.Add(currentItem);
                            }
                            ArgumentNullException.ThrowIfNull(currentItem, nameof(currentItem));

                            // --- 4. Ingredient ---
                            if (!await reader.IsDBNullAsync(ingIdOrd))
                            {
                                int ingredientId = reader.GetInt32(ingIdOrd);
                                if (currentItem.Ingredients?.Any(ing => ing.Id == ingredientId) != true)
                                {
                                    Ingredient ingredient = new Ingredient(
                                        ingredientId,
                                        currentRestaurant,
                                        reader.GetString(ingNameOrd),
                                        (double)reader.GetDecimal(ingQtyOrd)
                                    );
                                    currentItem.Ingredients ??= new List<Ingredient>();
                                    currentItem.Ingredients.Add(ingredient);
                                }
                            }
                        }
                    }
                }

            }
            return menus.Values.ToList();
        }
    }
}
