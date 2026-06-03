namespace _3_Lab_dto.Dtos
{
    public class DeptDto
    {
        public int Id { get; set; }

        public string? DeptName { get; set; }

        public string? DeptDesc { get; set; }

        public string? DeptLocation { get; set; }

        public int? DeptManager { get; set; }

        public DateOnly? ManagerHiredate { get; set; }

    }
    public class DeptWithStdNumDto
    {
        public int Id { get; set; }
        public int StdNum { get; set; }
        public string DeptName { get; set; }
    }
}
