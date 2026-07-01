using System.Linq.Expressions;
using SchoolApp.Core;
using SchoolApp.Models;

namespace SchoolApp.Repositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
    Task<User?> GetUserByUsernameAsync(string username);

        Task<PaginatedResult<User>> GetUsersAsync(int pageNumber, int pageSize,
              List<Expression<Func<User, bool>>> predicates);
    }
}
