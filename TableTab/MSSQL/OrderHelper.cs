using DTO;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TableTab.Models; // Your models namespace, where 'enum Status' is defined
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace MSSQL
{
    public class OrderHelper
    {
        private readonly string _connectionString;
        private readonly ILogger<OrderHelper> _logger;

        public OrderHelper(IConfiguration configuration, ILogger<OrderHelper> logger)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            _logger = logger;
            if (string.IsNullOrEmpty(_connectionString))
            {
                _logger.LogError("Database connection string 'DefaultConnection' is not configured.");
                throw new InvalidOperationException("Database connection string is not configured.");
            }
        }

        private SqlConnection GetConnection() => new SqlConnection(_connectionString);

        // ... GetTableByIdAsync (no change for Status enum) ...
        public async Task<Table> GetTableByIdAsync(int tableId)
        {
            Table table = null;
            string query = @"
                SELECT t.id AS TableId, t.qr_code AS TableQrCode, t.restaurant_id AS TableRestaurantId,
                       r.id AS RestaurantId, r.name AS RestaurantName, r.location AS RestaurantLocation, r.contact AS RestaurantContact, r.owner_id AS RestaurantOwnerId
                FROM dbo.Tables t
                LEFT JOIN dbo.Restaurants r ON t.restaurant_id = r.id
                WHERE t.id = @TableId;";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TableId", tableId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Restaurant restaurantForTable = null;
                                if (!reader.IsDBNull(reader.GetOrdinal("RestaurantId")))
                                {
                                    User owner = null;
                                    if (!reader.IsDBNull(reader.GetOrdinal("RestaurantOwnerId")))
                                    {
                                        owner = await GetUserByIdAsync(reader.GetInt32(reader.GetOrdinal("RestaurantOwnerId")));
                                    }
                                    restaurantForTable = new Restaurant(
                                        reader.GetInt32(reader.GetOrdinal("RestaurantId")),
                                        reader.GetString(reader.GetOrdinal("RestaurantName")),
                                        reader.IsDBNull(reader.GetOrdinal("RestaurantLocation")) ? null : reader.GetString(reader.GetOrdinal("RestaurantLocation")),
                                        reader.IsDBNull(reader.GetOrdinal("RestaurantContact")) ? null : reader.GetString(reader.GetOrdinal("RestaurantContact")),
                                        owner
                                    );
                                }
                                table = new Table(
                                    reader.GetInt32(reader.GetOrdinal("TableId")),
                                    restaurantForTable,
                                    reader.IsDBNull(reader.GetOrdinal("TableQrCode")) ? null : reader.GetString(reader.GetOrdinal("TableQrCode"))
                                );
                                // if (table != null) table.RestaurantId = reader.GetInt32(reader.GetOrdinal("TableRestaurantId"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetTableByIdAsync for TableId {TableId}", tableId);
            }
            return table;
        }


        // CORRECTED GetStatusByNameAsync for ENUM
        public async Task<TableTab.Models.Status?> GetStatusByNameAsync(string statusName) // Return nullable enum
        {
            // We don't need to query the DB if Status is a C# enum and its values are known at compile time.
            // We just parse the input string.
            // However, your OrderHub implies the status name comes from somewhere (like "Pending")
            // and might need validation against a predefined set.
            // If your dbo.Statuses table was meant to validate allowed string names,
            // then the query would be:
            // string query = "SELECT Name FROM dbo.Statuses WHERE Name = @StatusName;";
            // And if a row is found, then parse.
            // For now, direct parsing based on your enum definition.

            if (Enum.TryParse<TableTab.Models.Status>(statusName, true, out TableTab.Models.Status parsedStatus)) // true for case-insensitive
            {
                return parsedStatus;
            }
            else
            {
                _logger.LogWarning("Failed to parse status name '{StatusName}' to Status enum.", statusName);
                return null; // Or throw an exception, or return a default
            }
        }

        // ... GetUserByIdAsync (no change for Status enum) ...
        public async Task<User> GetUserByIdAsync(int userId)
        {
            User user = null;
            string query = "SELECT id, name, email, password FROM dbo.Users WHERE id = @UserId AND type = 'User';";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", userId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                user = new User(
                                    reader.GetInt32(reader.GetOrdinal("id")),
                                    reader.GetString(reader.GetOrdinal("name")),
                                    reader.GetString(reader.GetOrdinal("email")),
                                    reader.GetString(reader.GetOrdinal("password"))
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetUserByIdAsync for UserId {UserId}", userId);
            }
            return user;
        }

        // ... GetItemByIdAsync (no change for Status enum) ...
        public async Task<Item> GetItemByIdAsync(int itemId)
        {
            Item item = null;
            string query = @"
                SELECT id, menu_id, name, description, price, category AS CategoryId, image_url,
                       availability AS IsAvailable, calories, proteins, carbohydrates, fats,
                       milk, eggs, fish, peanuts, wheat, soybeans
                FROM dbo.Items WHERE id = @ItemId;";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ItemId", itemId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Menu menuForItem = await GetMenuByIdAsync(reader.GetInt32(reader.GetOrdinal("menu_id")));
                                List<Ingredient> ingredientsForItem = new List<Ingredient>();
                                item = new Item(
                                    reader.GetInt32(reader.GetOrdinal("id")), menuForItem,
                                    reader.GetString(reader.GetOrdinal("name")),
                                    reader.IsDBNull(reader.GetOrdinal("description")) ? null : reader.GetString(reader.GetOrdinal("description")),
                                    (double)reader.GetDecimal(reader.GetOrdinal("price")),
                                    reader.IsDBNull(reader.GetOrdinal("CategoryId")) ? (int?)null : reader.GetInt32(reader.GetOrdinal("CategoryId")),
                                    reader.IsDBNull(reader.GetOrdinal("image_url")) ? null : reader.GetString(reader.GetOrdinal("image_url")),
                                    reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                                    reader.IsDBNull(reader.GetOrdinal("calories")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("calories")),
                                    reader.IsDBNull(reader.GetOrdinal("proteins")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("proteins")),
                                    reader.IsDBNull(reader.GetOrdinal("carbohydrates")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("carbohydrates")),
                                    reader.IsDBNull(reader.GetOrdinal("fats")) ? (double?)null : (double)reader.GetDecimal(reader.GetOrdinal("fats")),
                                    reader.IsDBNull(reader.GetOrdinal("milk")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("milk")),
                                    reader.IsDBNull(reader.GetOrdinal("eggs")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("eggs")),
                                    reader.IsDBNull(reader.GetOrdinal("fish")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("fish")),
                                    reader.IsDBNull(reader.GetOrdinal("peanuts")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("peanuts")),
                                    reader.IsDBNull(reader.GetOrdinal("wheat")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("wheat")),
                                    reader.IsDBNull(reader.GetOrdinal("soybeans")) ? (bool?)null : reader.GetBoolean(reader.GetOrdinal("soybeans")),
                                    ingredientsForItem
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetItemByIdAsync for ItemId {ItemId}", itemId); }
            return item;
        }

        // CORRECTED CreateOrderAsync for ENUM Status
        public async Task<(Order order, string errorMessage)> CreateOrderAsync(
            int tableId,
            List<BasketItemDTO> itemDTOs,
            string initialStatusName = "PENDING", // Default to an enum string value
            int? userId = null)
        {
            if (itemDTOs == null || !itemDTOs.Any()) return (null, "Order must contain at least one item.");

            Table table = await GetTableByIdAsync(tableId);
            if (table == null) return (null, $"Table with ID {tableId} not found.");
            int restaurantIdForDetails;
            if (table.Restaurant != null) restaurantIdForDetails = table.Restaurant.Id;
            else if (table.Restaurant.Id > 0) restaurantIdForDetails = table.Restaurant.Id;
            else
            {
                _logger.LogError("Cannot determine Restaurant ID from Table {TableId} for order details.", table.Id);
                return (null, "Configuration error: Cannot link order details to a restaurant.");
            }

            TableTab.Models.Status? initialStatusEnumNullable = await GetStatusByNameAsync(initialStatusName);
            if (!initialStatusEnumNullable.HasValue)
            {
                _logger.LogWarning("Status '{StatusName}' is invalid. Defaulting order status to PENDING.", initialStatusName);
                initialStatusEnumNullable = TableTab.Models.Status.PENDING; // Default to a known enum value
            }
            TableTab.Models.Status initialStatusEnum = initialStatusEnumNullable.Value;


            User orderUser = userId.HasValue ? await GetUserByIdAsync(userId.Value) : null;
            // Your Order constructor takes 'Status status' (the enum type)
            var newOrderEntity = new Order(0, 0, table, orderUser, DateTime.UtcNow, initialStatusEnum, itemDTOs);

            using (var connection = GetConnection())
            {
                await connection.OpenAsync();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string orderInsertQuery = @"
                            INSERT INTO dbo.Orders (order_date, user_id, table_id, total_price, status)
                            VALUES (@OrderDateTime, @UserId, @TableId, @TotalPrice, @Status);
                            SELECT SCOPE_IDENTITY();";
                        int newOrderId;
                        double calculatedTotalPrice = 0;
                        using (var orderCommand = new SqlCommand(orderInsertQuery, connection, transaction))
                        {
                            orderCommand.Parameters.AddWithValue("@OrderDateTime", newOrderEntity.OrderDate);
                            orderCommand.Parameters.AddWithValue("@UserId", (object)orderUser?.Id ?? DBNull.Value);
                            orderCommand.Parameters.AddWithValue("@TableId", (object)table?.Id ?? DBNull.Value);
                            orderCommand.Parameters.AddWithValue("@TotalPrice", newOrderEntity.TotalPrice);
                            orderCommand.Parameters.AddWithValue("@Status", initialStatusEnum.ToString());

                            var result = await orderCommand.ExecuteScalarAsync();
                            if (result == null || !int.TryParse(result.ToString(), out newOrderId)) throw new Exception("Failed to get new Order ID.");
                            newOrderEntity.Id = newOrderId;
                        }
                        string detailInsertQuery = @"
                            INSERT INTO dbo.Order_Details (order_id, restaurant_id, item_id, quantity, subtotal)
                            VALUES (@OrderId, @RestaurantId, @ItemId, @Quantity, @Subtotal);";
                        foreach (var dto in itemDTOs)
                        {
                            Item dbItem = await GetItemByIdAsync(dto.ItemId);
                            if (dbItem == null) throw new Exception($"Item ID {dto.ItemId} not found for order detail.");
                            if (!dbItem.Availability) throw new Exception($"Item '{dbItem.Name}' is unavailable.");
                            double itemSubtotal = dto.ItemQuantity * dbItem.Price;
                            calculatedTotalPrice += itemSubtotal;
                            using (var detailCommand = new SqlCommand(detailInsertQuery, connection, transaction))
                            {
                                detailCommand.Parameters.AddWithValue("@OrderId", newOrderEntity.Id);
                                detailCommand.Parameters.AddWithValue("@RestaurantId", restaurantIdForDetails);
                                detailCommand.Parameters.AddWithValue("@ItemId", dto.ItemId);
                                detailCommand.Parameters.AddWithValue("@Quantity", dto.ItemQuantity);
                                detailCommand.Parameters.AddWithValue("@Subtotal", itemSubtotal);
                                await detailCommand.ExecuteNonQueryAsync();
                            }
                        }
                        string orderUpdateQuery = "UPDATE dbo.Orders SET total_price = @TotalPrice WHERE id = @OrderId;";
                        using (var orderUpdateCommand = new SqlCommand(orderUpdateQuery, connection, transaction))
                        {
                            orderUpdateCommand.Parameters.AddWithValue("@TotalPrice", calculatedTotalPrice);
                            orderUpdateCommand.Parameters.AddWithValue("@OrderId", newOrderEntity.Id);
                            await orderUpdateCommand.ExecuteNonQueryAsync();
                        }
                        transaction.Commit();
                        newOrderEntity.TotalPrice = calculatedTotalPrice;
                        return (newOrderEntity, null);
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.LogError(ex, "Error creating order for table {TableId}.", table.Id);
                        return (null, $"Error creating order: {ex.Message}");
                    }
                }
            }
        }

        // CORRECTED UpdateOrderStatusAsync for ENUM
        public async Task<bool> UpdateOrderStatusAsync(int orderId, string newStatusName)
        {
            // Validate new status string against the enum
            TableTab.Models.Status? parsedStatus = await GetStatusByNameAsync(newStatusName);
            if (!parsedStatus.HasValue)
            {
                _logger.LogError("Status name '{NewStatusName}' is not a valid Status enum value.", newStatusName);
                return false;
            }

            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    string updateQuery = "UPDATE dbo.Orders SET status = @Status WHERE id = @OrderId;";
                    using (var command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Status", parsedStatus.Value.ToString());
                        command.Parameters.AddWithValue("@OrderId", orderId);

                        int rowsAffected = await command.ExecuteNonQueryAsync();
                        if (rowsAffected == 0)
                        {
                            _logger.LogWarning("Order ID {OrderId} not found for status update.", orderId);
                            return false;
                        }

                        _logger.LogInformation("Order ID {OrderId} status updated to '{Status}'.", orderId, parsedStatus.Value);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update status for Order ID {OrderId}", orderId);
                return false;
            }
        }


        // CORRECTED GetOrderByIdAsync for ENUM Status
        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            Order order = null;
            string orderQuery = @"
                SELECT o.id AS OrderId, o.order_date AS OrderDateTime, o.user_id AS OrderUserId,
                       o.table_id AS OrderTableId, o.total_price AS OrderTotalPrice,
                       t.id AS TableId, t.qr_code AS TableQrCode, t.restaurant_id AS TableRestaurantId
                FROM dbo.Orders o
                LEFT JOIN dbo.Tables t ON o.table_id = t.id
                WHERE o.id = @OrderId;";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(orderQuery, connection))
                    {
                        command.Parameters.AddWithValue("@OrderId", orderId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                Table orderTable = null;
                                if (!reader.IsDBNull(reader.GetOrdinal("OrderTableId")))
                                {
                                    Restaurant restaurantForTable = null;
                                    if (!reader.IsDBNull(reader.GetOrdinal("TableRestaurantId")))
                                    {
                                        restaurantForTable = await GetRestaurantByIdAsync(reader.GetInt32(reader.GetOrdinal("TableRestaurantId")));
                                    }
                                    orderTable = new Table(
                                        reader.GetInt32(reader.GetOrdinal("TableId")),
                                        restaurantForTable,
                                        reader.IsDBNull(reader.GetOrdinal("TableQrCode")) ? null : reader.GetString(reader.GetOrdinal("TableQrCode"))
                                    );
                                    // if (orderTable != null) orderTable.RestaurantId = reader.GetInt32(reader.GetOrdinal("TableRestaurantId"));
                                }
                                User orderUser = null;
                                if (!reader.IsDBNull(reader.GetOrdinal("OrderUserId")))
                                {
                                    orderUser = await GetUserByIdAsync(reader.GetInt32(reader.GetOrdinal("OrderUserId")));
                                }
                                DateTime orderDateTime = DateTime.Today + reader.GetTimeSpan(reader.GetOrdinal("OrderDateTime"));
                                // Since status is not in DB, assign a default for in-memory object
                                TableTab.Models.Status currentOrderStatus = TableTab.Models.Status.PENDING; // Default

                                order = new Order(
                                    reader.GetInt32(reader.GetOrdinal("OrderId")),
                                    reader.IsDBNull(reader.GetOrdinal("OrderTotalPrice")) ? 0.0 : (double)reader.GetDecimal(reader.GetOrdinal("OrderTotalPrice")),
                                    orderTable, orderUser, orderDateTime, currentOrderStatus, new List<BasketItemDTO>()
                                );
                            }
                        }
                    }
                    if (order != null)
                    {
                        string detailsQuery = @"
                            SELECT od.item_id, i.name AS ItemName, i.price AS ItemPrice, od.quantity
                            FROM dbo.Order_Details od JOIN dbo.Items i ON od.item_id = i.id
                            WHERE od.order_id = @OrderId;";
                        using (var detailCommand = new SqlCommand(detailsQuery, connection))
                        {
                            detailCommand.Parameters.AddWithValue("@OrderId", orderId);
                            using (var detailReader = await detailCommand.ExecuteReaderAsync())
                            {
                                while (await detailReader.ReadAsync())
                                {
                                    order.Items.Add(new BasketItemDTO
                                    {
                                        ItemId = detailReader.GetInt32(detailReader.GetOrdinal("item_id")),
                                        ItemName = detailReader.GetString(detailReader.GetOrdinal("ItemName")),
                                        ItemPrice = (decimal)detailReader.GetDecimal(detailReader.GetOrdinal("ItemPrice")),
                                        ItemQuantity = detailReader.GetInt32(detailReader.GetOrdinal("quantity")),
                                    });
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetOrderByIdAsync for OrderId {OrderId}", orderId); }
            return order;
        }

        // Helper methods (private)
        // ... GetMenuByIdAsync (no change for Status enum) ...
        private async Task<Menu> GetMenuByIdAsync(int menuId)
        {
            Menu menu = null;
            string query = @"
                SELECT m.id AS MenuId, m.name AS MenuName, m.description AS MenuDescription,
                       m.start_time AS MenuStartTime, m.end_time AS MenuEndTime, m.restaurant_id AS MenuRestaurantId,
                       r.id AS RestaurantId, r.name AS RestaurantName, r.location AS RestaurantLocation, r.contact AS RestaurantContact, r.owner_id AS RestaurantOwnerId
                FROM dbo.Menus m
                JOIN dbo.Restaurants r ON m.restaurant_id = r.id
                WHERE m.id = @MenuId;";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@MenuId", menuId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                User owner = null;
                                if (!reader.IsDBNull(reader.GetOrdinal("RestaurantOwnerId")))
                                {
                                    owner = await GetUserByIdAsync(reader.GetInt32(reader.GetOrdinal("RestaurantOwnerId")));
                                }
                                Restaurant restaurantForMenu = new Restaurant(
                                    reader.GetInt32(reader.GetOrdinal("RestaurantId")),
                                    reader.GetString(reader.GetOrdinal("RestaurantName")),
                                    reader.IsDBNull(reader.GetOrdinal("RestaurantLocation")) ? null : reader.GetString(reader.GetOrdinal("RestaurantLocation")),
                                    reader.IsDBNull(reader.GetOrdinal("RestaurantContact")) ? null : reader.GetString(reader.GetOrdinal("RestaurantContact")),
                                    owner
                                );
                                menu = new Menu(
                                    reader.GetInt32(reader.GetOrdinal("MenuId")),
                                    restaurantForMenu,
                                    reader.GetString(reader.GetOrdinal("MenuName")),
                                    reader.IsDBNull(reader.GetOrdinal("MenuDescription")) ? null : reader.GetString(reader.GetOrdinal("MenuDescription"))
                                );
                                if (!reader.IsDBNull(reader.GetOrdinal("MenuStartTime"))) menu.StartTime = DateTime.Today + reader.GetTimeSpan(reader.GetOrdinal("MenuStartTime"));
                                if (!reader.IsDBNull(reader.GetOrdinal("MenuEndTime"))) menu.EndTime = DateTime.Today + reader.GetTimeSpan(reader.GetOrdinal("MenuEndTime"));
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetMenuByIdAsync for MenuId {MenuId}", menuId); }
            return menu;
        }


        public async Task<List<Order>> GetActiveOrdersAsync()
        {
            var orders = new List<Order>();

            string query = @"
        SELECT o.id AS OrderId, o.order_date, o.total_price, o.table_id, o.user_id,
               t.id AS TableId, t.qr_code,
               od.item_id, od.quantity,
               i.name AS ItemName, i.price AS ItemPrice
        FROM dbo.Orders o
        JOIN dbo.Order_Details od ON o.id = od.order_id
        JOIN dbo.Items i ON od.item_id = i.id
        LEFT JOIN dbo.Tables t ON o.table_id = t.id
        WHERE o.status IS NULL OR o.status != @ServedStatus
        ORDER BY o.id DESC;";

            using (var conn = GetConnection())
            {
                await conn.OpenAsync();
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ServedStatus", TableTab.Models.Status.SERVED.ToString());

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        var orderDict = new Dictionary<int, Order>();

                        while (await reader.ReadAsync())
                        {
                            int orderId = reader.GetInt32(reader.GetOrdinal("OrderId"));

                            if (!orderDict.ContainsKey(orderId))
                            {
                                var table = new Table(
                                    reader.GetInt32(reader.GetOrdinal("TableId")),
                                    null,
                                    reader.IsDBNull(reader.GetOrdinal("qr_code")) ? null : reader.GetString(reader.GetOrdinal("qr_code"))
                                );

                                var order = new Order(
                                    orderId,
                                    (double)reader.GetDecimal(reader.GetOrdinal("total_price")),
                                    table,
                                    null, // User is optional
                                    DateTime.Today + reader.GetTimeSpan(reader.GetOrdinal("order_date")),
                                    TableTab.Models.Status.PENDING, // Default if not stored
                                    new List<BasketItemDTO>()
                                );

                                orderDict[orderId] = order;
                            }

                            // Add item
                            var item = new BasketItemDTO
                            {
                                ItemId = reader.GetInt32(reader.GetOrdinal("item_id")),
                                ItemName = reader.GetString(reader.GetOrdinal("ItemName")),
                                ItemPrice = reader.GetDecimal(reader.GetOrdinal("ItemPrice")),
                                ItemQuantity = reader.GetInt32(reader.GetOrdinal("quantity"))
                            };

                            orderDict[orderId].Items.Add(item);
                        }

                        orders = orderDict.Values.ToList();
                    }
                }
            }

            return orders;
        }


        // ... GetRestaurantByIdAsync (no change for Status enum) ...
        private async Task<Restaurant> GetRestaurantByIdAsync(int restaurantId)
        {
            Restaurant restaurant = null;
            string query = @"
                SELECT r.id AS RestaurantId, r.name AS RestaurantName, r.location AS RestaurantLocation,
                       r.contact AS RestaurantContact, r.owner_id AS RestaurantOwnerId, r.publicKey
                FROM dbo.Restaurants r
                WHERE r.id = @RestaurantId;";
            try
            {
                using (var connection = GetConnection())
                {
                    await connection.OpenAsync();
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RestaurantId", restaurantId);
                        using (var reader = await command.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                User owner = null;
                                if (!reader.IsDBNull(reader.GetOrdinal("RestaurantOwnerId")))
                                {
                                    owner = await GetUserByIdAsync(reader.GetInt32(reader.GetOrdinal("RestaurantOwnerId")));
                                }
                                restaurant = new Restaurant(
                                    reader.GetInt32(reader.GetOrdinal("RestaurantId")),
                                    reader.GetString(reader.GetOrdinal("RestaurantName")),
                                    reader.IsDBNull(reader.GetOrdinal("RestaurantLocation")) ? null : reader.GetString(reader.GetOrdinal("RestaurantLocation")),
                                    reader.IsDBNull(reader.GetOrdinal("RestaurantContact")) ? null : reader.GetString(reader.GetOrdinal("RestaurantContact")),
                                    owner
                                );
                                // if(restaurant != null && !reader.IsDBNull(reader.GetOrdinal("publicKey"))) { /* restaurant.PublicKey = ... */ }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { _logger.LogError(ex, "Error in GetRestaurantByIdAsync for RestaurantId {RestaurantId}", restaurantId); }
            return restaurant;
        }
    }
}