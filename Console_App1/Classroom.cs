using Console_App1.Exceptions;

namespace Console_App1.Models
{
    public class Classroom
    {
        private static int _idCounter = 1;
        public int Id { get; set; }
        public string Name { get; set; }
        public ClassroomType Type { get; set; }
        public List<Student> Students { get; set; }

        public Classroom(string name, ClassroomType type)
        {
            Id = _idCounter++;
            Name = name;
            Type = type;
            Students = new List<Student>();
        }

        public void AddStudent(Student student)
        {
            int limit = Type == ClassroomType.Backend ? 20 : 15;

            if (Students.Count >= limit)
            {
                Console.WriteLine($"Bu sinifde maksimum {limit} telebe ola biler!");
                return;
            }

            Students.Add(student);
        }

        public void DeleteStudent(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                throw new StudentNotFoundException("Telebe tapılmadı!");
            }

            Students.Remove(student);
            Console.WriteLine(" Telebe silindi.");
        }
    }
}

