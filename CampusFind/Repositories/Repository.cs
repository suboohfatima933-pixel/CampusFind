
using System.Reflection;
using Dapper;
using CampusFind.Data;
using CampusFind.Interfaces;

namespace CampusFind.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly string _tableName;
        private readonly string _primaryKey;

        public Repository(
            IDbConnectionFactory connectionFactory,
            string tableName,
            string primaryKey)
        {
            _connectionFactory = connectionFactory;
            _tableName = tableName;
            _primaryKey = primaryKey;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryAsync<T>(
                $"SELECT * FROM [{_tableName}]");
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<T>(
                $"SELECT * FROM [{_tableName}] WHERE [{_primaryKey}] = @Id",
                new { Id = id });
        }

        public async Task<int> AddAsync(T entity)
        {
            using var connection = _connectionFactory.CreateConnection();

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != _primaryKey)
                .ToArray();

            var columns = string.Join(", ", properties.Select(p => $"[{p.Name}]"));
            var parameters = string.Join(", ", properties.Select(p => $"@{p.Name}"));

            var sql = $"INSERT INTO [{_tableName}] ({columns}) VALUES ({parameters}); SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            using var connection = _connectionFactory.CreateConnection();

            var properties = typeof(T).GetProperties()
                .Where(p => p.Name != _primaryKey)
                .ToArray();

            var setClause = string.Join(", ",
                properties.Select(p => $"[{p.Name}] = @{p.Name}"));

            var sql = $"UPDATE [{_tableName}] SET {setClause} WHERE [{_primaryKey}] = @{_primaryKey}";

            return await connection.ExecuteAsync(sql, entity) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _connectionFactory.CreateConnection();

            var sql = $"DELETE FROM [{_tableName}] WHERE [{_primaryKey}] = @Id";

            return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
        }
    }
}
