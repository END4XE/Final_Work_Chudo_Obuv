using ChudoObuv.Models;
using ChudoObuv.Services;
using Microsoft.Data.SqlClient;

namespace ChudoObuv.Data
{
    public class DatabaseHelper
    {
        public User? AuthenticateByLogin(string login)
        {
            const string query = @"
                SELECT u.UserId, u.LastName, u.FirstName, u.MiddleName, u.Login, r.RoleName
                FROM Users u
                INNER JOIN Roles r ON u.RoleId = r.RoleId
                WHERE u.Login = @Login";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Login", login.Trim());

            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    UserId = reader.GetInt32(0),
                    LastName = reader.GetString(1),
                    FirstName = reader.GetString(2),
                    MiddleName = reader.GetString(3),
                    Login = reader.GetString(4),
                    RoleName = reader.GetString(5)
                };
            }

            return null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();
            const string query = @"
                SELECT u.UserId, u.LastName, u.FirstName, u.MiddleName, u.Login, r.RoleName
                FROM Users u
                INNER JOIN Roles r ON u.RoleId = r.RoleId
                ORDER BY u.LastName, u.FirstName";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32(0),
                    LastName = reader.GetString(1),
                    FirstName = reader.GetString(2),
                    MiddleName = reader.GetString(3),
                    Login = reader.GetString(4),
                    RoleName = reader.GetString(5)
                });
            }

            return users;
        }

        public List<string> GetCategories()
        {
            var categories = new List<string>();
            const string query = "SELECT CategoryName FROM Categories ORDER BY CategoryName";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                categories.Add(reader.GetString(0));
            }

            return categories;
        }

        public List<Product> GetProducts()
        {
            var products = new List<Product>();

            // Границы предыдущего календарного месяца для проверки условия скидки 25%
            var (prevMonthStart, prevMonthEnd) = PriceCalculator.GetPreviousCalendarMonthRange(DateTime.Today);

            const string query = @"
                SELECT 
                    p.ProductId,
                    p.CategoryId,
                    c.CategoryName,
                    sc.SubcategoryName,
                    m.ManufacturerName,
                    p.ProductName,
                    ISNULL(p.ImageFile, '') AS ImageFile,
                    ISNULL(p.Description, '') AS Description,
                    ISNULL(p.Composition, '') AS Composition,
                    p.Price,
                    ISNULL(SUM(si.Quantity), 0) AS TotalQuantity,
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM OrderItems oi
                        INNER JOIN Orders o ON oi.OrderId = o.OrderId
                        INNER JOIN StockItems si2 ON oi.StockItemId = si2.StockItemId
                        WHERE si2.ProductId = p.ProductId
                          AND o.OrderDate BETWEEN @PrevStart AND @PrevEnd
                    ) THEN 1 ELSE 0 END AS OrderedPrevMonth
                FROM Products p
                INNER JOIN Categories c ON p.CategoryId = c.CategoryId
                INNER JOIN Subcategories sc ON p.SubcategoryId = sc.SubcategoryId
                INNER JOIN Manufacturers m ON p.ManufacturerId = m.ManufacturerId
                LEFT JOIN StockItems si ON p.ProductId = si.ProductId
                GROUP BY p.ProductId, p.CategoryId, c.CategoryName, sc.SubcategoryName,
                         m.ManufacturerName, p.ProductName, p.ImageFile, p.Description,
                         p.Composition, p.Price
                ORDER BY p.ProductId";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@PrevStart", prevMonthStart);
            command.Parameters.AddWithValue("@PrevEnd", prevMonthEnd);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                decimal basePrice = reader.GetDecimal(9);
                bool orderedPrevMonth = reader.GetInt32(11) == 1;
                decimal finalPrice = PriceCalculator.CalculatePriceWithDiscount(basePrice, orderedPrevMonth);

                products.Add(new Product
                {
                    ProductId = reader.GetInt32(0),
                    CategoryId = reader.GetInt32(1),
                    CategoryName = reader.GetString(2),
                    SubcategoryName = reader.GetString(3),
                    ManufacturerName = reader.GetString(4),
                    ProductName = reader.GetString(5),
                    ImageFile = reader.GetString(6),
                    Description = reader.GetString(7),
                    Composition = reader.GetString(8),
                    BasePrice = basePrice,
                    FinalPrice = finalPrice,
                    HasDiscount = !orderedPrevMonth,
                    TotalQuantity = reader.GetInt32(10)
                });
            }

            return products;
        }

        public List<StockItem> GetStockItemsByProduct(int productId)
        {
            var items = new List<StockItem>();
            const string query = @"
                SELECT si.StockItemId, si.ProductId, s.SizeValue, si.Quantity
                FROM StockItems si
                INNER JOIN Sizes s ON si.SizeId = s.SizeId
                WHERE si.ProductId = @ProductId
                ORDER BY s.SizeValue";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ProductId", productId);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new StockItem
                {
                    StockItemId = reader.GetInt32(0),
                    ProductId = reader.GetInt32(1),
                    SizeValue = reader.GetDecimal(2),
                    Quantity = reader.GetInt32(3)
                });
            }

            return items;
        }

        public int CreateOrder(int userId, DateTime orderDate, List<CartItem> items)
        {
            using var connection = new SqlConnection(AppConfig.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string insertOrderSql = @"
                    INSERT INTO Orders (OrderDate, UserId)
                    OUTPUT INSERTED.OrderId
                    VALUES (@OrderDate, @UserId)";

                int orderId;
                using (var orderCmd = new SqlCommand(insertOrderSql, connection, transaction))
                {
                    orderCmd.Parameters.AddWithValue("@OrderDate", orderDate.Date);
                    orderCmd.Parameters.AddWithValue("@UserId", userId);
                    orderId = (int)orderCmd.ExecuteScalar();
                }

                // Внутри транзакции проверяем остаток и списываем каждую позицию заказа
                foreach (CartItem item in items)
                {
                    const string checkStockSql = "SELECT Quantity FROM StockItems WHERE StockItemId = @StockItemId";
                    int available;
                    using (var checkCmd = new SqlCommand(checkStockSql, connection, transaction))
                    {
                        checkCmd.Parameters.AddWithValue("@StockItemId", item.StockItemId);
                        available = (int)checkCmd.ExecuteScalar();
                    }

                    if (available < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Недостаточно товара «{item.ProductName}» (размер {item.SizeValue:0.#}). Доступно: {available}.");
                    }

                    const string insertItemSql = @"
                        INSERT INTO OrderItems (OrderId, StockItemId, Quantity, UnitPrice)
                        VALUES (@OrderId, @StockItemId, @Quantity, @UnitPrice)";

                    using (var itemCmd = new SqlCommand(insertItemSql, connection, transaction))
                    {
                        itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                        itemCmd.Parameters.AddWithValue("@StockItemId", item.StockItemId);
                        itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        itemCmd.ExecuteNonQuery();
                    }

                    const string updateStockSql = @"
                        UPDATE StockItems
                        SET Quantity = Quantity - @Quantity
                        WHERE StockItemId = @StockItemId";

                    using (var stockCmd = new SqlCommand(updateStockSql, connection, transaction))
                    {
                        stockCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                        stockCmd.Parameters.AddWithValue("@StockItemId", item.StockItemId);
                        stockCmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
                return orderId;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<Order> GetOrders()
        {
            var orders = new List<Order>();
            const string query = @"
                SELECT 
                    o.OrderId,
                    o.OrderDate,
                    o.UserId,
                    u.LastName + ' ' + u.FirstName + ' ' + u.MiddleName AS ClientFullName,
                    ISNULL(SUM(oi.Quantity * oi.UnitPrice), 0) AS TotalAmount
                FROM Orders o
                INNER JOIN Users u ON o.UserId = u.UserId
                LEFT JOIN OrderItems oi ON o.OrderId = oi.OrderId
                GROUP BY o.OrderId, o.OrderDate, o.UserId, u.LastName, u.FirstName, u.MiddleName
                ORDER BY o.OrderDate DESC, o.OrderId DESC";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32(0),
                    OrderDate = reader.GetDateTime(1),
                    UserId = reader.GetInt32(2),
                    ClientFullName = reader.GetString(3),
                    TotalAmount = reader.GetDecimal(4)
                });
            }

            return orders;
        }

        public List<OrderItem> GetOrderItems(int orderId)
        {
            var items = new List<OrderItem>();
            const string query = @"
                SELECT 
                    oi.OrderItemId,
                    oi.OrderId,
                    oi.StockItemId,
                    p.ProductName,
                    m.ManufacturerName,
                    s.SizeValue,
                    oi.Quantity,
                    oi.UnitPrice
                FROM OrderItems oi
                INNER JOIN StockItems si ON oi.StockItemId = si.StockItemId
                INNER JOIN Products p ON si.ProductId = p.ProductId
                INNER JOIN Manufacturers m ON p.ManufacturerId = m.ManufacturerId
                INNER JOIN Sizes s ON si.SizeId = s.SizeId
                WHERE oi.OrderId = @OrderId";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@OrderId", orderId);

            connection.Open();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new OrderItem
                {
                    OrderItemId = reader.GetInt32(0),
                    OrderId = reader.GetInt32(1),
                    StockItemId = reader.GetInt32(2),
                    ProductName = reader.GetString(3),
                    ManufacturerName = reader.GetString(4),
                    SizeValue = reader.GetDecimal(5),
                    Quantity = reader.GetInt32(6),
                    UnitPrice = reader.GetDecimal(7)
                });
            }

            return items;
        }

        public void DeleteOrder(int orderId)
        {
            using var connection = new SqlConnection(AppConfig.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                // Возвращаем зарезервированные пары на склад до каскадного удаления заказа
                const string restoreStockSql = @"
                    UPDATE si
                    SET si.Quantity = si.Quantity + oi.Quantity
                    FROM StockItems si
                    INNER JOIN OrderItems oi ON si.StockItemId = oi.StockItemId
                    WHERE oi.OrderId = @OrderId";

                using (var restoreCmd = new SqlCommand(restoreStockSql, connection, transaction))
                {
                    restoreCmd.Parameters.AddWithValue("@OrderId", orderId);
                    restoreCmd.ExecuteNonQuery();
                }

                const string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                using (var deleteCmd = new SqlCommand(deleteOrderSql, connection, transaction))
                {
                    deleteCmd.Parameters.AddWithValue("@OrderId", orderId);
                    deleteCmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void UpdateOrderDate(int orderId, DateTime newDate)
        {
            const string query = "UPDATE Orders SET OrderDate = @OrderDate WHERE OrderId = @OrderId";

            using var connection = new SqlConnection(AppConfig.ConnectionString);
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@OrderDate", newDate.Date);
            command.Parameters.AddWithValue("@OrderId", orderId);

            connection.Open();
            command.ExecuteNonQuery();
        }

        public void DeleteOrderItem(int orderItemId)
        {
            using var connection = new SqlConnection(AppConfig.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string restoreStockSql = @"
                    UPDATE si
                    SET si.Quantity = si.Quantity + oi.Quantity
                    FROM StockItems si
                    INNER JOIN OrderItems oi ON si.StockItemId = oi.StockItemId
                    WHERE oi.OrderItemId = @OrderItemId";

                using (var restoreCmd = new SqlCommand(restoreStockSql, connection, transaction))
                {
                    restoreCmd.Parameters.AddWithValue("@OrderItemId", orderItemId);
                    restoreCmd.ExecuteNonQuery();
                }

                const string deleteSql = "DELETE FROM OrderItems WHERE OrderItemId = @OrderItemId";
                using (var deleteCmd = new SqlCommand(deleteSql, connection, transaction))
                {
                    deleteCmd.Parameters.AddWithValue("@OrderItemId", orderItemId);
                    deleteCmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}
