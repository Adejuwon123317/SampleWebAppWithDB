namespace SampleWebAppWithDB.Entities
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        //One To Many Relationship 
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
