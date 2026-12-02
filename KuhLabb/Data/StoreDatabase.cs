using Microsoft.Data.SqlClient;
using KuhLabb.Models;

namespace KuhLabb.Data
{
    public class StoreUser
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int RoleId { get; set; }
    }

    public class StoreDatabase
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=AuthAppDB;Trusted_Connection=True;TrustServerCertificate=True";

        public StoreDatabase()
        {
            using var connection = new SqlConnection(connectionString); connection.Open();
            var sql = @"
IF OBJECT_ID('dbo.KuhProducts','U') IS NULL CREATE TABLE dbo.KuhProducts(Id int IDENTITY PRIMARY KEY, Name nvarchar(200) NOT NULL UNIQUE, Price decimal(18,2) NOT NULL CHECK(Price>=0), Count int NOT NULL CHECK(Count>=0));
IF OBJECT_ID('dbo.KuhCustomers','U') IS NULL CREATE TABLE dbo.KuhCustomers(UserId int PRIMARY KEY REFERENCES dbo.Users(Id), Balance decimal(18,2) NOT NULL DEFAULT 0 CHECK(Balance>=0));
IF OBJECT_ID('dbo.KuhCart','U') IS NULL CREATE TABLE dbo.KuhCart(UserId int NOT NULL REFERENCES dbo.KuhCustomers(UserId) ON DELETE CASCADE, ProductName nvarchar(200) NOT NULL);";
            using var command = new SqlCommand(sql, connection); command.ExecuteNonQuery();
        }

        public StoreUser? Authenticate(string login, string password)
        {
            using var connection = new SqlConnection(connectionString); connection.Open();
            using var command = new SqlCommand("SELECT u.Id,u.FullName,u.RoleId FROM dbo.Users u WHERE u.Login=@login AND u.Password=@password", connection);
            command.Parameters.AddWithValue("@login", login); command.Parameters.AddWithValue("@password", password);
            using var reader = command.ExecuteReader();
            return reader.Read() ? new StoreUser { Id = reader.GetInt32(0), Name = reader.GetString(1), RoleId = reader.GetInt32(2) } : null;
        }

        public Shop LoadShop()
        {
            var shop = new Shop(); using var connection = new SqlConnection(connectionString); connection.Open();
            using var command = new SqlCommand("SELECT Name,Price,Count FROM dbo.KuhProducts ORDER BY Id", connection); using var reader = command.ExecuteReader();
            while (reader.Read()) shop.Products.Add(new Product(reader.GetString(0), reader.GetDecimal(1), reader.GetInt32(2)));
            return shop;
        }

        public Customer LoadCustomer(int id, string name, Shop shop)
        {
            using var connection = new SqlConnection(connectionString); connection.Open();
            using (var create = new SqlCommand("IF NOT EXISTS(SELECT 1 FROM dbo.KuhCustomers WHERE UserId=@id) INSERT dbo.KuhCustomers(UserId) VALUES(@id)", connection)) { create.Parameters.AddWithValue("@id", id); create.ExecuteNonQuery(); }
            using var balanceCommand = new SqlCommand("SELECT Balance FROM dbo.KuhCustomers WHERE UserId=@id", connection); balanceCommand.Parameters.AddWithValue("@id", id);
            var customer = new Customer(name, (decimal)balanceCommand.ExecuteScalar()!);
            using var cartCommand = new SqlCommand("SELECT ProductName FROM dbo.KuhCart WHERE UserId=@id", connection);
            cartCommand.Parameters.AddWithValue("@id", id);
            using var reader = cartCommand.ExecuteReader();
            while (reader.Read())
            {
                string productName = reader.GetString(0);
                foreach (Product product in shop.Products)
                {
                    if (product.Name == productName && customer.Cart.Count < 5)
                    {
                        customer.Cart.Add(product);
                        break;
                    }
                }
            }
            return customer;
        }

        public void SaveShop(Shop shop)
        {
            using var connection = new SqlConnection(connectionString); connection.Open(); using var transaction = connection.BeginTransaction();
            try
            {
                using (var clear = new SqlCommand("DELETE dbo.KuhProducts", connection, transaction)) clear.ExecuteNonQuery();
                foreach (var product in shop.Products) { using var insert = new SqlCommand("INSERT dbo.KuhProducts(Name,Price,Count) VALUES(@name,@price,@count)", connection, transaction); insert.Parameters.AddWithValue("@name", product.Name); insert.Parameters.AddWithValue("@price", product.Price); insert.Parameters.AddWithValue("@count", product.Count); insert.ExecuteNonQuery(); }
                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public void SaveBalance(int id, decimal balance) { using var c = new SqlConnection(connectionString); c.Open(); using var cmd = new SqlCommand("UPDATE dbo.KuhCustomers SET Balance=@balance WHERE UserId=@id", c); cmd.Parameters.AddWithValue("@balance", balance); cmd.Parameters.AddWithValue("@id", id); cmd.ExecuteNonQuery(); }
        public void SaveCart(int id, Customer customer)
        {
            using var c = new SqlConnection(connectionString); c.Open(); using var t = c.BeginTransaction();
            using (var del = new SqlCommand("DELETE dbo.KuhCart WHERE UserId=@id", c, t)) { del.Parameters.AddWithValue("@id", id); del.ExecuteNonQuery(); }
            foreach (var p in customer.Cart) { using var add = new SqlCommand("INSERT dbo.KuhCart(UserId,ProductName) VALUES(@id,@name)", c, t); add.Parameters.AddWithValue("@id", id); add.Parameters.AddWithValue("@name", p.Name); add.ExecuteNonQuery(); }
            t.Commit();
        }
        public void SavePurchase(int id, Customer customer, Shop shop)
        {
            using var connection = new SqlConnection(connectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                using (var balance = new SqlCommand("UPDATE dbo.KuhCustomers SET Balance=@balance WHERE UserId=@id", connection, transaction))
                {
                    balance.Parameters.AddWithValue("@balance", customer.Balance);
                    balance.Parameters.AddWithValue("@id", id);
                    balance.ExecuteNonQuery();
                }

                using (var clearProducts = new SqlCommand("DELETE dbo.KuhProducts", connection, transaction))
                {
                    clearProducts.ExecuteNonQuery();
                }

                foreach (Product product in shop.Products)
                {
                    using var addProduct = new SqlCommand("INSERT dbo.KuhProducts(Name,Price,Count) VALUES(@name,@price,@count)", connection, transaction);
                    addProduct.Parameters.AddWithValue("@name", product.Name);
                    addProduct.Parameters.AddWithValue("@price", product.Price);
                    addProduct.Parameters.AddWithValue("@count", product.Count);
                    addProduct.ExecuteNonQuery();
                }

                using (var clearCart = new SqlCommand("DELETE dbo.KuhCart WHERE UserId=@id", connection, transaction))
                {
                    clearCart.Parameters.AddWithValue("@id", id);
                    clearCart.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public void AddUser(string name, string login, string password, int role) { using var c = new SqlConnection(connectionString); c.Open(); using var cmd = new SqlCommand("INSERT dbo.Users(FullName,Login,Password,RoleId) VALUES(@name,@login,@password,@role)", c); cmd.Parameters.AddWithValue("@name", name); cmd.Parameters.AddWithValue("@login", login); cmd.Parameters.AddWithValue("@password", password); cmd.Parameters.AddWithValue("@role", role); cmd.ExecuteNonQuery(); }
        public void EditUser(string oldLogin, string name, string login, string password, int role) { using var c = new SqlConnection(connectionString); c.Open(); using var cmd = new SqlCommand("UPDATE dbo.Users SET FullName=@name,Login=@newLogin,Password=@password,RoleId=@role WHERE Login=@oldLogin", c); cmd.Parameters.AddWithValue("@name", name); cmd.Parameters.AddWithValue("@newLogin", login); cmd.Parameters.AddWithValue("@password", password); cmd.Parameters.AddWithValue("@role", role); cmd.Parameters.AddWithValue("@oldLogin", oldLogin); if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Пользователь не найден."); }
        public void RemoveUser(string login) { using var c = new SqlConnection(connectionString); c.Open(); using var cmd = new SqlCommand("DELETE dbo.Users WHERE Login=@login", c); cmd.Parameters.AddWithValue("@login", login); if (cmd.ExecuteNonQuery() == 0) throw new InvalidOperationException("Пользователь не найден."); }
    }
}
