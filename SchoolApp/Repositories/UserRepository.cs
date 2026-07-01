using Microsoft.EntityFrameworkCore;
using SchoolApp.Core;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {

        public UserRepository(SchoolMVCModelFirstDockerDB context) : base(context) { }

        public async Task<User?> GetUserByUsernameAsync(string username) =>
        await _context.Users
        .Include(u => u.Role)
        .FirstOrDefaultAsync(u => u.Username == username);


        public async Task<PaginatedResult<User>> GetUsersAsync(int pageNumber, int pageSize, List<System.Linq.Expressions.Expression<Func<User, bool>>> predicates)
        {
            int totalRecords;
            IQueryable<User> query = _context.Users;    // δεν εκτελειται

            if (predicates != null && predicates.Count() > 0)
            {
                foreach (var predicate in predicates)
                {
                    query = query.Where(predicate);   // yponoeitai to And

                }
            }
            totalRecords = await query.CountAsync();
            int skip = (pageNumber - 1) * pageSize;

            var data = await query
                .OrderBy(u => u.Id)     // panta xreiazetai order by
                .Skip(skip)
                .Take(pageSize)
                .ToListAsync();     // εκτελειται

            

            return new PaginatedResult<User>()
            {
                Data = data,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}