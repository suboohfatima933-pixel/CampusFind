
using System.Data;

namespace CampusFind.Data
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
