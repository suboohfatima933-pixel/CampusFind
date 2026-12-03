
using Dapper;
using CampusFind.Data;
using CampusFind.Interfaces;
using CampusFind.Models;

namespace CampusFind.Repositories
{
    public class ClaimRepository : IClaimRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ClaimRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<ItemClaim>> GetByFoundItemIdAsync(int foundItemId)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                SELECT * FROM Claims
                WHERE FoundItemId = @FoundItemId
                ORDER BY CreatedAt DESC";
            return await connection.QueryAsync<ItemClaim>(sql, new { FoundItemId = foundItemId });
        }

        public async Task<IEnumerable<ItemClaim>> GetByOwnerIdAsync(string ownerId)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                SELECT c.*
                FROM Claims c
                INNER JOIN FoundItems f ON f.FoundItemId = c.FoundItemId
                WHERE f.UserId = @OwnerId
                ORDER BY c.CreatedAt DESC";
            return await connection.QueryAsync<ItemClaim>(sql, new { OwnerId = ownerId });
        }

        public async Task<int> AddAsync(ItemClaim claim)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                INSERT INTO Claims (FoundItemId, UserId, Message, Status)
                OUTPUT INSERTED.ClaimId
                VALUES (@FoundItemId, @UserId, @Message, @Status)";
            return await connection.ExecuteScalarAsync<int>(sql, claim);
        }

        public async Task<bool> UpdateStatusAsync(int claimId, int foundItemId, string status)
        {
            using var connection = _connectionFactory.CreateConnection();
            const string sql = @"
                UPDATE Claims
                SET Status = @Status
                WHERE ClaimId = @ClaimId
                AND FoundItemId = @FoundItemId
                AND Status = 'Pending'";
            var rows = await connection.ExecuteAsync(sql, new
            {
                ClaimId = claimId,
                FoundItemId = foundItemId,
                Status = status
            });
            return rows > 0;
        }
    }
}
