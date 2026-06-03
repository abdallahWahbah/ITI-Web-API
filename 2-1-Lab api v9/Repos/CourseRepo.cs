using _2_Lab_v9.DAL;
using _2_Lab_v9.Models;

namespace _2_Lab_v9.Repos
{
    public class CourseRepo
    {
        ITIDbContext dbContext;
        public CourseRepo(ITIDbContext _dbContext)
        {
            dbContext = _dbContext;
        }
        public List<Course> GetAll()
        {
            return dbContext.Courses.ToList();
        }
        public Course GetById(int id)
        {
            return dbContext.Courses.Find(id);
        }
        public Course GetByName(string name)
        {
            return dbContext.Courses.FirstOrDefault(crs => crs.CrsName == name);
        }
        public Course Add(Course crs)
        {
            dbContext.Courses.Add(crs);
            return crs;
        }
        public Course Edit(Course crs)
        {
            dbContext.Courses.Update(crs);
            return crs;
        }
        public void Remove(Course crs)
        {
            dbContext.Courses.Remove(crs);
        }
        public int Save()
        {
            return dbContext.SaveChanges();
        }
        
    }
}
