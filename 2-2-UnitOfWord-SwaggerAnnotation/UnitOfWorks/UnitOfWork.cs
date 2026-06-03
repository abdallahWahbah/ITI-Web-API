using _3_Lab_dto.Repos;

namespace _3_Lab_dto.UnitOfWorks
{
    public class UnitOfWork
    {
        ItiContext dbContext;
        GenericRepo<Department> internalDepartmentRepo;
        GenericRepo<Student> internalStudentRepo;

        public UnitOfWork(ItiContext itiContext)
        {
            dbContext = itiContext;

            //departmentRepo = new GenericRepo<Department>(dbContext);
            //studentRepo = new GenericRepo<Student>(dbContext);
        }
        public GenericRepo<Student> studentRepo
        {
            get
            {
                if (internalStudentRepo == null)
                    internalStudentRepo = new GenericRepo<Student>(dbContext);
                return internalStudentRepo;
            }
        }
        public GenericRepo<Department> departmentRepo
        {
            get
            {
                if (internalDepartmentRepo == null)
                    internalDepartmentRepo = new GenericRepo<Department>(dbContext);
                return internalDepartmentRepo;
            }
        }

        public void Save()
        {
            dbContext.SaveChanges();
        }
    }
}
