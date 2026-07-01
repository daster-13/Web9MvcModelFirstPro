using SchoolApp.Data;

namespace SchoolApp.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {

    private readonly SchoolMVCModelFirstDockerDB _context;
        public IUserRepository UserRepository { get;}
        public IStudentRepository StudentRepository { get;}

        public ICourseRepository CourseRepository { get;}

        public ITeacherRepository TeacherRepository { get;}

        public UnitOfWork(SchoolMVCModelFirstDockerDB context)
        {
           _context = context;
            UserRepository = new UserRepository(context);
            TeacherRepository = new TeacherRepository(context);
            StudentRepository = new StudentRepository(context);
            CourseRepository = new CourseRepository(context);

        }
        public async Task<bool> SaveAsync() 
       {
            return await _context.SaveChangesAsync() > 0;    // commit and rollback
       }
    }
}
