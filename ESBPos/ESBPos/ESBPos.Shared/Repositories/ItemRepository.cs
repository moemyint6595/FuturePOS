using Entity.Models;
using Entity.Services;

namespace ESBPos.Shared.Repositories
{
    public class ItemRepository(ILocalDatabaseService database)
    {
        private readonly ILocalDatabaseService _database = database;

        public async Task<bool> ToggleItemAvailabilityAsync(string itemId)
        {
            var item = await _database.GetByIdAsync<Item>(itemId);
            if (item == null) return false;

            item.IsAvailable = !item.IsAvailable;
            await _database.UpdateAsync(item);
            return true;
        }
            
        public async Task<List<Item>> GetLowStockItemsAsync()
        {
            var items = await _database.GetAllAsync<Item>();
            return items.Where(x => x.StockQuantity <= x.LowStockThreshold && x.TrackInventory)
                       .ToList();
        }

        public async Task<bool> UpdateStockAsync(string itemId, int quantityChange)
        {
            var item = await _database.GetByIdAsync<Item>(itemId);
            if (item == null) return false;

            item.StockQuantity += quantityChange;
            if (item.StockQuantity <= 0)
            {
                item.IsAvailable = false;
            }

            await _database.UpdateAsync(item);
            return true;
        }
    }
}
