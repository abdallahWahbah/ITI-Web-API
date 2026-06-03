namespace _3_Lab_dto.Dtos
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public int? Age { get; set; }
        public int? DeptNum { get; set; }
        public int? supervisorId { get; set; }
    }
    public class StdDeptNameSuperName
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string DeptName { get; set; }
        public string SupervisorName { get; set; }
    }
}
