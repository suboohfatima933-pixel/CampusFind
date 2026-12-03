
using Dapper;
using CampusFind.Data;
using CampusFind.Interfaces;
using CampusFind.Models;

namespace CampusFind.Repositories
{
    public class LostItemRepository : ILostItemRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public LostItemRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<LostItem>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = "SELECT * FROM LostItems ORDER BY CreatedAt DESC";

            return await connection.QueryAsync<LostItem>(sql);
        }

        public async Task<LostItem?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = "SELECT * FROM LostItems WHERE LostItemId = @Id";

            return await connection.QueryFirstOrDefaultAsync<LostItem>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(LostItem item)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                INSERT INTO LostItems
                (UserId, CategoryId, ItemName, Description, Location, LostDate, ImagePath, Status)
                OUTPUT INSERTED.LostItemId
                VALUES
                (@UserId, @CategoryId, @ItemName, @Description, @Location, @LostDate, @ImagePath, @Status)";

            return await connection.ExecuteScalarAsync<int>(sql, item);
        }

        public async Task<bool> UpdateAsync(LostItem item)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                UPDATE LostItems
                SET CategoryId = @CategoryId,
                    ItemName = @ItemName,
                    Description = @Description,
                    Location = @Location,
                    LostDate = @LostDate,
                    ImagePath = @ImagePath,
                    Status = @Status
                WHERE LostItemId = @LostItemId";

            var rows = await connection.ExecuteAsync(sql, item);

            return rows > 0;
        }

        public async Task<bool> UpdateStatusAsync(int id, string userId, string status)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                UPDATE LostItems
                SET Status = @Status
                WHERE LostItemId = @Id
                AND UserId = @UserId
                AND Status = 'Active'";

            var rows = await connection.ExecuteAsync(sql, new
            {
                Id = id,
                UserId = userId,
                Status = status
            });

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = "DELETE FROM LostItems WHERE LostItemId = @Id";

            var rows = await connection.ExecuteAsync(sql, new { Id = id });

            return rows > 0;
        }

        public async Task<IEnumerable<LostItem>> SearchAsync(string? searchTerm, int? categoryId)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = @"
                SELECT *
                FROM LostItems
                WHERE (@SearchTerm IS NULL OR ItemName LIKE '%' + @SearchTerm + '%')
                AND (@CategoryId IS NULL OR CategoryId = @CategoryId)
                ORDER BY CreatedAt DESC";

            return await connection.QueryAsync<LostItem>(sql, new
            {
                SearchTerm = string.IsNullOrWhiteSpace(searchTerm) ? null : searchTerm,
                CategoryId = categoryId
            });
        }
    }
}
