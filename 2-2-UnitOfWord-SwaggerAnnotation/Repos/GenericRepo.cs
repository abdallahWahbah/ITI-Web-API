using Microsoft.EntityFrameworkCore;

namespace _3_Lab_dto.Repos
{
    public class GenericRepo<T> where T : class
    {
        ItiContext dbContext;
        public GenericRepo(ItiContext _context)
        {
            dbContext = _context;
        }
        public List<T> GetAll()
        {
            return dbContext.Set<T>().ToList();
        }
        public T GetOne(int? id)
        {
            return dbContext.Set<T>().Find(id);
        }
        public Department GetDeptByName(string name)
        {
            return dbContext.Set<Department>().FirstOrDefault(s => s.DeptName == name);
        }
        public Department GetDeptWithNumOfStd(string deptName)
        {
            Department dept = dbContext.Departments.Where(dept => dept.DeptName == deptName).Include(dept => dept.Students).FirstOrDefault();
            return dept;
        }
        public T GetStudentWithDeptName(int id)
        {
            return dbContext.Set<T>()
                .Include("Dept")
                .FirstOrDefault(e => EF.Property<int>(e, "StId") == id);
        }
        public T Add(T newItem)
        {
            dbContext.Set<T>().Add(newItem);
            return newItem;
        }
        public T Edit(T item)
        {
            dbContext.Set<T>().Update(item);
            return item;
        }
        public void Remove(T item)
        {
            dbContext.Set<T>().Remove(item);
        }

    }
}
