using System.Linq.Expressions;
using SchoolApp.Core;
using SchoolApp.Models;

namespace SchoolApp.Repositories
{
    public interface ITeacherRepository : IBaseRepository<Teacher>
    {
        Task<List<Course>>GetTracherCourseAsync(int teacherId);
        Task<User?> GetUserTeacherByUsernameAsync(string username);
        Task<PaginatedResult<User>> GetPaginatedTeacherAsync(int pageNumber, int pageSize,
            List<Expression<Func<User, bool>>> predicates);
    }
}
