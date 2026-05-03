using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using Entity.Models;
using Entity.Services;

namespace ESBPos.Services
{
    public class LocalDatabaseService : ILocalDatabaseService
    {
        private SQLiteAsyncConnection _database = default!;
        private readonly string _dbPath;

        public LocalDatabaseService()
        {
            _dbPath = Path.Combine(FileSystem.AppDataDirectory, "esbpos.db");
        }

        public async Task InitializeAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);

            // Create tables
            await _database.CreateTableAsync<Category>();
            await _database.CreateTableAsync<SubCategory>();
            await _database.CreateTableAsync<Tax>();
            await _database.CreateTableAsync<Discount>();
            await _database.CreateTableAsync<Item>();
            await _database.CreateTableAsync<UserLevel>();
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Sale>();
            await _database.CreateTableAsync<SaleItem>();

            // Create indexes for better performance
            await _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_item_category ON Item(CategoryId)");
            await _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_item_available ON Item(IsAvailable)");
            await _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_sale_date ON Sale(SaleDate)");
            await _database.ExecuteAsync("CREATE INDEX IF NOT EXISTS idx_saleitem_sale ON SaleItem(SaleId)");

            // Seed initial data if needed
            await SeedInitialDataAsync();
        }

        private async Task SeedInitialDataAsync()
        {
            // Check if admin user level exists
            var adminLevel = await GetByIdAsync<UserLevel>("admin");
            if (adminLevel == null)
            {
                // Create default user levels
                var adminUserLevel = new UserLevel
                {
                    Id = "admin",
                    Name = "Administrator",
                    Permissions = new UserPermissions
                    {
                        CanManageUsers = true,
                        CanManageItems = true,
                        CanManageSales = true,
                        CanViewReports = true,
                        CanApplyDiscounts = true,
                        CanVoidSales = true,
                        CanAccessSettings = true,
                        CanManageInventory = true
                    }
                };

                var cashierUserLevel = new UserLevel
                {
                    Id = "cashier",
                    Name = "Cashier",
                    Permissions = new UserPermissions
                    {
                        CanManageUsers = false,
                        CanManageItems = false,
                        CanManageSales = true,
                        CanViewReports = false,
                        CanApplyDiscounts = true,
                        CanVoidSales = false,
                        CanAccessSettings = false,
                        CanManageInventory = false
                    }
                };

                await InsertAsync(adminUserLevel);
                await InsertAsync(cashierUserLevel);

                // Create default admin user (password: admin123)
                var adminUser = new User
                {
                    Id = "admin",
                    Username = "admin",
                    PasswordHash = HashPassword("admin123"), // Implement your hashing method
                    FullName = "System Administrator",
                    UserLevelId = "admin",
                    IsActive = true
                };

                await InsertAsync(adminUser);
            }

            // Add default tax if none exists
            var taxes = await GetAllAsync<Tax>();
            if (!taxes.Any())
            {
                await InsertAsync(new Tax
                {
                    Id = "tax_default",
                    Name = "Standard VAT",
                    Rate = 10m,
                    IsActive = true
                });
            }
        }

        private string HashPassword(string password)
        {
            // Implement proper password hashing (e.g., BCrypt)
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        public SQLiteAsyncConnection GetConnection() => _database;

        public async Task<int> InsertAsync<T>(T entity) where T : BaseEntity, new()
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.UpdatedAt = DateTime.UtcNow;
            return await _database.InsertAsync(entity);
        }

        public async Task<int> UpdateAsync<T>(T entity) where T : BaseEntity, new()
        {
            entity.UpdatedAt = DateTime.UtcNow;
            return await _database.UpdateAsync(entity);
        }

        public async Task<int> DeleteAsync<T>(T entity) where T : BaseEntity, new()
        {
            entity.IsDeleted = true;
            return await _database.UpdateAsync(entity);
        }

        public async Task<T> GetByIdAsync<T>(string id) where T : BaseEntity, new()
        {
            return await _database.Table<T>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task<List<T>> GetAllAsync<T>() where T : BaseEntity, new()
        {
            return await _database.Table<T>().Where(x => !x.IsDeleted).ToListAsync();
        }

        public async Task<List<Item>> GetAvailableItemsAsync()
        {
            return await _database.Table<Item>()
                .Where(x => x.IsAvailable && !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<Item>> GetItemsByCategoryAsync(Guid categoryId)
        {
            return await _database.Table<Item>()
                .Where(x => x.CategoryId == categoryId && x.IsAvailable && !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<Sale?> GetSaleWithItemsAsync(Guid saleId)
        {
            var sale = await GetByIdAsync<Sale>(saleId.ToString());
            if (sale != null)
            {
                sale.SaleItems = await _database.Table<SaleItem>()
                    .Where(x => x.SaleId == saleId && !x.IsDeleted)
                    .ToListAsync();
            }
            return sale;
        }

        public async Task<List<Sale>> GetSalesByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _database.Table<Sale>()
                .Where(x => x.SaleDate >= start && x.SaleDate <= end && !x.IsDeleted)
                .OrderByDescending(x => x.SaleDate)
                .ToListAsync();
        }

        public async Task UpdateItemAvailabilityAsync(string itemId, bool isAvailable)
        {
            var item = await GetByIdAsync<Item>(itemId);
            if (item != null)
            {
                item.IsAvailable = isAvailable;
                item.UpdatedAt = DateTime.UtcNow;
                await _database.UpdateAsync(item);
            }
        }

        public Task<List<Item>> GetItemsByCategoryAsync(string categoryId)
        {
            throw new NotImplementedException();
        }

        public Task<Sale> GetSaleWithItemsAsync(string saleId)
        {
            throw new NotImplementedException();
        }
    }
}