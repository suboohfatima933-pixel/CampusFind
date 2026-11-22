
using Dapper;
using CampusFind.Data;
using CampusFind.Interfaces;
using CampusFind.Models;

namespace CampusFind.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public CategoryRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = "SELECT * FROM Categories ORDER BY CategoryName";

            return await connection.QueryAsync<Category>(sql);
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            const string sql = "SELECT * FROM Categories WHERE CategoryId = @Id";

            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }
    }
}
