
using Dapper;
using CampusFind.Data;
using CampusFind.Interfaces;
using CampusFind.Models;

namespace CampusFind.Repositories
{
    public class FoundItemRepository : IFoundItemRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public FoundItemRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<FoundItem>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT * FROM FoundItems ORDER BY CreatedAt DESC";
            return await connection.QueryAsync<FoundItem>(sql);
        }

        public async Task<IEnumerable<FoundItem>> GetByUserIdAsync(string userId)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT * FROM FoundItems WHERE UserId = @UserId ORDER BY CreatedAt DESC";
            return await connection.QueryAsync<FoundItem>(sql, new { UserId = userId });
        }

        public async Task<FoundItem?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "SELECT * FROM FoundItems WHERE FoundItemId = @Id";
            return await connection.QueryFirstOrDefaultAsync<FoundItem>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(FoundItem item)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                INSERT INTO FoundItems
                (UserId, CategoryId, ItemName, Description, Location, FoundDate, ImagePath, Status)
                OUTPUT INSERTED.FoundItemId
                VALUES
                (@UserId, @CategoryId, @ItemName, @Description, @Location, @FoundDate, @ImagePath, @Status)";
            return await connection.ExecuteScalarAsync<int>(sql, item);
        }

        public async Task<bool> UpdateAsync(FoundItem item)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                UPDATE FoundItems
                SET CategoryId = @CategoryId,
                    ItemName = @ItemName,
                    Description = @Description,
                    Location = @Location,
                    FoundDate = @FoundDate,
                    ImagePath = @ImagePath,
                    Status = @Status
                WHERE FoundItemId = @FoundItemId";
            var rows = await connection.ExecuteAsync(sql, item);
            return rows > 0;
        }

        public async Task<IEnumerable<FoundItem>> SearchAsync(string? searchTerm, int? categoryId)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                SELECT *
                FROM FoundItems
                WHERE (@SearchTerm IS NULL OR ItemName LIKE '%' + @SearchTerm + '%')
                AND (@CategoryId IS NULL OR CategoryId = @CategoryId)
                ORDER BY CreatedAt DESC";
            return await connection.QueryAsync<FoundItem>(sql, new
            {
                SearchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm,
                CategoryId = categoryId
            });
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = "DELETE FROM FoundItems WHERE FoundItemId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
