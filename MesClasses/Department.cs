namespace MesClasses
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = null!;
        public ICollection<Employee>? Employees { get; set; }
    }
}