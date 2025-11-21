using System.ComponentModel.DataAnnotations;

namespace SampleWebAppWithDB.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Display(Name ="First Name")]
        [Required,StringLength(50)]
        public string FirstName { get; set; }
        [Display(Name = "Last Name")]
        [Required, StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [Range(18,120)]
        public int Age { get; set; }

    }
}
