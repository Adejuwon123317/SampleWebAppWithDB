using System.ComponentModel.DataAnnotations;

namespace SampleWebAppWithDB.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DOB { get; set; }
        public string EmailAddress { get; set; }= string.Empty;
        public string HomeAddress { get; set; }=string.Empty;

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }
    }
}
