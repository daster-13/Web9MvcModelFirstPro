using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SchoolApp.Core;
using SchoolApp.Data;
using SchoolApp.Models;

namespace SchoolApp.Repositories
{
    public class TeacherRepository: BaseRepository<Teacher>, ITeacherRepository
    {

       public TeacherRepository(SchoolMvc9Context context): base(context) { }


        public async Task<User?> GetUserTeacherByUsernameAsync(string username)
        {
            var userTeacher = await _context.Users
                 .Include(u => u.Teacher)    //Eager loading like Join in SQL
                 .Where(u => u.Username == username && u.Teacher != null)
                 .SingleOrDefaultAsync();  //fetches 0 or 1 results, throws Exceptions

            return userTeacher;
        }

        public async Task<PaginatedResult<User>> GetPaginatedTeacherAsync(int pageNumber, int pageSize, List<Expression<Func<User, bool>>> predicates)
        {
            int totalRecords;
            IQueryable<User> query = _context.Users
             .Include(u => u.Teacher)
             .Where(u => u.Teacher != null);  // filtering only users who are teachers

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
                .ToListAsync();



            return new PaginatedResult<User>()
            {
                Data = data,
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<Course>>GetTracherCourses Async(int teacherId)
        {
            List<Course> courses;

            courses = await _context.Courses
            .Where(c => c.TeacherId == teacherId)
            .ToListAsync();

            return courses;
        }

        

      
    }
}
