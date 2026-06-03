using _3_Lab_dto.Dtos;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace _3_Lab_dto.Repos
{
    public interface IStudentRepo
    {
        public List<StudentDto> GetAllStudents();
        public StudentDto GetStudent(int id);
        public StdDeptNameSuperName GetStudentWithDeptName(int id);
        public Student GetStudentModel(int id);
        public StudentDto AddStudent(StudentDto student);
        public StudentDto Edit(StudentDto student);
        public void Remove(Student std);
        public void Save();
    }
}
