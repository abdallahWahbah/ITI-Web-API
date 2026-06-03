using _3_Lab_dto.Dtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace _3_Lab_dto.Repos
{
    public class StudentListRepo: IStudentRepo
    {
        IMapper Mapper { get; }
        static List<StudentDto> sts = new List<StudentDto>()
        {
            new StudentDto() { Id = 1, FirstName = "lise user 1", Address = "Cairo", DeptNum = 10 },
            new StudentDto() { Id = 2, FirstName = "lise user 2", Address = "Giza", DeptNum = 20 },
            new StudentDto() { Id = 3, FirstName = "lise user 3", Address = "Alex", DeptNum = 30 },
            new StudentDto() { Id = 4, FirstName = "lise user 4", Address = "Mansoura", DeptNum = 40 },
        };

        public List<StudentDto> GetAllStudents()
        {
            return sts;
        }
        public StudentDto GetStudent(int id)
        {
            return sts.Find(s => s.Id == id);
        }
        public StdDeptNameSuperName GetStudentWithDeptName(int id) { return new StdDeptNameSuperName(); }
        public Student GetStudentModel(int id) { return new Student(); }
        public StudentDto AddStudent(StudentDto student)
        {
            sts.Add(student);
            return student;
        }
        public StudentDto Edit(StudentDto student)
        {
            StudentDto std = sts.FirstOrDefault(s => s.Id == student.Id);

            std.FirstName = student.FirstName;
            std.Address = student.Address;
            std.DeptNum = student.DeptNum;

            return std;
        }
        public void Remove(Student std)
        {
            StudentDto stdDto = new StudentDto
            {
                Id = std.StId,
                FirstName = std.StFname,
                Address = std.StAddress,
                DeptNum = std.DeptId
            };

            var existing = sts.FirstOrDefault(s => s.Id == stdDto.Id);
            if (existing != null)
                sts.Remove(existing);
        }
        public void Save()
        {
        }
    }
}
