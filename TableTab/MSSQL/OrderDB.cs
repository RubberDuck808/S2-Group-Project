using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TableTab.Models;

namespace MSSQL
{
    public class OrderDB
    {
        private readonly string _connectionString;
        public OrderDB(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        public Order GetOrderData(string id)
        {
            Order order = new Order();

            return order;
        }
        public async Task<int> InsertOrderWithDetailsAsync(Order order)
        {
            int orderId = 0;
            if (order.Id == Guid.Empty)
            {
                order.Id = Guid.NewGuid();
            }
            if (order.Table == null )
            {
                throw new ArgumentException("Order must have an associated Table with a valid RestaurantId.");
            }
            
            for (int i = 0; i < order.Items.Count; i++)
            {
                order.TotalPrice += order.Items[i].Price;
            }
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        const string insertOrderSql = @"
                        INSERT INTO [dbo].[Orders] (uuid, order_date, user_id, table_id, total_price, status)
                        OUTPUT INSERTED.id
                        VALUES (@UUID, @OrderDate, @UserId, @TableId, @TotalPrice, @Status);";

                        int newOrderIntId;
                        using (SqlCommand orderCommand = new SqlCommand(insertOrderSql, connection, transaction))
                        {
                            orderCommand.Parameters.AddWithValue("@UUID", order.Id);
                            orderCommand.Parameters.AddWithValue("@OrderDate", order.OrderDate);
                            orderCommand.Parameters.AddWithValue("@UserId", (order.User?.Id != 0 && order.User?.Id != null) ? (object)order.User.Id : DBNull.Value);
                            orderCommand.Parameters.AddWithValue("@TableId", (order.Table?.Id != 0 && order.Table?.Id != null) ? (object)order.Table.Id : DBNull.Value);
                            orderCommand.Parameters.AddWithValue("@TotalPrice", order.TotalPrice);
                            orderCommand.Parameters.AddWithValue("@Status", order.Status);

                            orderId = (int)await orderCommand.ExecuteScalarAsync();
                            
                        }

                        const string insertOrderDetailSql = @"
                        INSERT INTO [dbo].[Order_Details] (order_id, restaurant_id, item_id, quantity, subtotal)
                        VALUES (@OrderUUID, @RestaurantId, @ItemId, @Quantity, @Subtotal);";

                        if (order.Items != null)
                        {
                            foreach (var item in order.Items)
                            {
                                using (SqlCommand detailCommand = new SqlCommand(insertOrderDetailSql, connection, transaction))
                                {
                                    detailCommand.Parameters.AddWithValue("@OrderUUID", orderId);
                                    detailCommand.Parameters.AddWithValue("@RestaurantId", 1);
                                    detailCommand.Parameters.AddWithValue("@ItemId", item.Id);
                                    detailCommand.Parameters.AddWithValue("@Quantity", 1);
                                    detailCommand.Parameters.AddWithValue("@Subtotal", 1 * item.Price);
                                    await detailCommand.ExecuteNonQueryAsync();
                                }
                            }
                        }
                        transaction.Commit();
                        return orderId;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
        public async Task<Order?> GetOrderByIdAsync(Guid orderId)
    {
        Order? order = null;
        const string orderSqlQuery = @"
            SELECT order_date, user_id, table_id, total_price, UUID
            FROM [dbo].[Orders]
            WHERE UUID = @OrderId;";

        const string itemsSqlQuery = @"
            SELECT oi.item_id, i.name, oi.quantity, i.price, oi.notes 
            FROM [dbo].[OrderItems] oi
            INNER JOIN [dbo].[Items] i ON oi.item_id = i.id
            WHERE oi.order_id = @OrderId;";

        using (SqlConnection connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            using (SqlCommand orderCommand = new SqlCommand(orderSqlQuery, connection))
            {
                orderCommand.Parameters.AddWithValue("@OrderId", orderId);

                using (SqlDataReader reader = await orderCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        order = new Order
                        {
                            Id = reader.GetGuid(reader.GetOrdinal("UUID")),
                            OrderDate = reader.GetDateTime(reader.GetOrdinal("order_date")),
                            TotalPrice = Convert.ToDouble(reader.GetDecimal(reader.GetOrdinal("total_price"))),
                            Status = (Status)reader.GetInt32(reader.GetOrdinal("status")),
                            //SpecialInstructions = reader.IsDBNull(reader.GetOrdinal("special_instructions")) ? null : reader.GetString(reader.GetOrdinal("special_instructions")),
                            Items = new List<Item>()
                        };

                        int userIdOrdinal = reader.GetOrdinal("user_id");
                        if (!await reader.IsDBNullAsync(userIdOrdinal))
                        {
                            //order.User = new User { Id = reader.GetInt32(userIdOrdinal) };
                        }

                        int tableIdOrdinal = reader.GetOrdinal("table_id");
                        if (!await reader.IsDBNullAsync(tableIdOrdinal))
                        {
                            order.Table = new Table { Id = reader.GetInt32(tableIdOrdinal) };
                        }
                    }
                }
            }

            if (order != null)
            {
                using (SqlCommand itemsCommand = new SqlCommand(itemsSqlQuery, connection))
                {
                    itemsCommand.Parameters.AddWithValue("@OrderId", orderId);
                    using (SqlDataReader itemReader = await itemsCommand.ExecuteReaderAsync())
                    {
                        while (await itemReader.ReadAsync())
                        {
                            /*var item = new Item
                            {
                                Id = itemReader.GetInt32(itemReader.GetOrdinal("item_id")),
                                Name = itemReader.GetString(itemReader.GetOrdinal("name")),
                                Quantity = itemReader.GetInt32(itemReader.GetOrdinal("quantity")),
                                Price = Convert.ToDouble(itemReader.GetDecimal(itemReader.GetOrdinal("price"))),
                                Notes = itemReader.IsDBNull(itemReader.GetOrdinal("notes")) ? null : itemReader.GetString(itemReader.GetOrdinal("notes"))
                            };
                            order.Items.Add(item);*/
                        }
                    }
                }
            }
        }
        return order;
    }
        public async Task<Dictionary<string, int>> GetTimes(int resId)
        {
            var result = new Dictionary<string, int>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();
                string query = @"
            SELECT 
                RIGHT('0' + CAST(DATEPART(HOUR, o.order_date) AS VARCHAR(2)), 2) AS OrderHour,
                COUNT(*) AS OrderCount
            FROM Orders o
            JOIN Order_Details od ON o.id = od.order_id
            WHERE od.restaurant_id = @RestaurantId
            GROUP BY DATEPART(HOUR, o.order_date)
            ORDER BY OrderHour;
        ";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RestaurantId", resId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string hour = reader.GetString(0); // e.g., "14"
                            int count = reader.GetInt32(1);
                            result[hour + ":00"] = count; // Optional formatting
                        }
                    }
                }
            }

            return result;
        }
        public async Task<Dictionary<string, int>> GetSoldItems(int resId)
        {
            var itemSales = new Dictionary<string, int>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"
            SELECT i.name, SUM(od.quantity) AS total_sold
            FROM Order_Details od
            JOIN Orders o ON od.order_id = o.id
            JOIN Tables t ON o.table_id = t.id
            JOIN Restaurants r ON t.restaurant_id = r.id
            JOIN Items i ON od.item_id = i.id
            WHERE r.id = @restaurantId
            GROUP BY i.name";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@restaurantId", resId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string itemName = reader.GetString(0);
                            int totalSold = reader.GetInt32(1);

                            itemSales[itemName] = totalSold;
                        }
                    }
                }
            }
            return itemSales;
        }
        public async Task<Dictionary<string, int>> GetUserRoles()
        {
            var userRoles = new Dictionary<string, int>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                string query = @"
            SELECT type, COUNT(*) AS total
            FROM Users
            GROUP BY type";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string role = reader.GetString(0);
                            int count = reader.GetInt32(1);
                            userRoles[role] = count;
                        }
                    }
                }
            }
            return userRoles;
        }
        public async Task<double> GetTotalRevenueAsync()
        {
            double totalRevenue = 0;

            string query = "SELECT SUM(total_price) FROM [dbi546325_dbtabletap].[dbo].[Orders]";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                if (result != DBNull.Value)
                {
                    totalRevenue = Convert.ToDouble(result);
                }
            }

            return totalRevenue;
        }
    }
}
