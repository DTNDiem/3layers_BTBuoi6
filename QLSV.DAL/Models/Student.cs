
namespace DAL.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public double Grade { get; set; }
        public int? ClassId { get; set; }
    }
}
