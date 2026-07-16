namespace Stage_2_Lesson_03_Homeworks.Models
{
    public class Person
    {
        public int Id { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public string FirstName { get; set; } = String.Empty;
        public string LastName { get; set; } = String.Empty;
        public string JobPosition { get; set; } = String.Empty;
        public double Salary { get; set; }
        public double WorkExperience { get; set; }
        public Address PersonAddress { get; set; } = new ();

    }
}
