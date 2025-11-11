namespace Console_App1.Models
{
    public class Student
    {
        private static int _idCounter = 1;
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }

        public Student(string name, string surname)
        {
            Id = _idCounter++;
            Name = name;
            Surname = surname;
        }
    }
}

