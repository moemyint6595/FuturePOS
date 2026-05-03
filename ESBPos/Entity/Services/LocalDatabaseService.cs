using Entity.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entity.Services
{
    public interface ILocalDatabaseService
    {
        Task InitializeAsync();
        SQLiteAsyncConnection GetConnection();

        // Generic CRUD operations
        Task<int> InsertAsync<T>(T entity) where T : BaseEntity, new();
        Task<int> UpdateAsync<T>(T entity) where T : BaseEntity, new();
        Task<int> DeleteAsync<T>(T entity) where T : BaseEntity, new();
        Task<T> GetByIdAsync<T>(string id) where T : BaseEntity, new();
        Task<List<T>> GetAllAsync<T>() where T : BaseEntity, new();

        // Specific queries
        Task<List<Item>> GetAvailableItemsAsync();
        Task<List<Item>> GetItemsByCategoryAsync(string categoryId);
        Task<Sale> GetSaleWithItemsAsync(string saleId);
        Task<List<Sale>> GetSalesByDateRangeAsync(DateTime start, DateTime end);
        Task UpdateItemAvailabilityAsync(string itemId, bool isAvailable);
    }
}
