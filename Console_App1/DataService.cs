using Console_App1.Models;
using Console_App1.Helpers;
using Console_App1.Exceptions;

namespace Console_App1.Services
{
    public class DataService : IDataService
    {
        private List<Classroom> _classrooms;

        public DataService()
        {
            _classrooms = FileHelper.Load();
        }

        public void CreateClassroom()
        {
            Console.Write("Sinif adı : ");
            string name = Console.ReadLine();

            while (!ValidationHelper.IsValidClassName(name))
            {
                Console.Write("Yanlış format! Yeniden daxil et : ");
                name = Console.ReadLine();
            }

            Console.WriteLine("1. Backend  2. Frontend");
            Console.Write("Sinif tipi seç: ");
            int type = int.Parse(Console.ReadLine());
            ClassroomType classType = (ClassroomType)type;

            Classroom classroom = new Classroom(name, classType);
            _classrooms.Add(classroom);
            FileHelper.Save(_classrooms);

            Console.WriteLine(" Sinif yaradıldı!");
        }

        public void CreateStudent()
        {
            if (_classrooms.Count == 0)
                throw new ClassroomNotFoundException("Heç bir sinif yoxdur!");

            Console.Write("Ad: ");
            string name = Console.ReadLine();
            while (!ValidationHelper.IsValidName(name))
            {
                Console.Write("Yanlış ad! Yeniden daxil et: ");
                name = Console.ReadLine();
            }

            Console.Write("Soyad: ");
            string surname = Console.ReadLine();
            while (!ValidationHelper.IsValidName(surname))
            {
                Console.Write("Yanlış soyad! Yeniden daxil et: ");
                surname = Console.ReadLine();
            }

            Console.WriteLine("Mövcud sinifler:");
            foreach (var c in _classrooms)
                Console.WriteLine($"{c.Id}. {c.Name} ({c.Type})");

            Console.Write("Sinif ID-sini daxil et: ");
            int id = int.Parse(Console.ReadLine());

            var classroom = _classrooms.FirstOrDefault(c => c.Id == id);
            if (classroom == null)
                throw new ClassroomNotFoundException("Sinif tapılmadı!");

            Student student = new Student(name, surname);
            classroom.AddStudent(student);
            FileHelper.Save(_classrooms);

            Console.WriteLine("Telebe elave edildi!");
        }

        public void ShowAllStudents()
        {
            foreach (var c in _classrooms)
            {
                Console.WriteLine($" {c.Name} ({c.Type})");
                if (c.Students.Count == 0)
                    Console.WriteLine("Telebe yoxdur.");
                else
                    foreach (var s in c.Students)
                        Console.WriteLine($"ID: {s.Id} | {s.Name} {s.Surname}");
            }
        }

        public void ShowStudentsByClassroom()
        {
            Console.Write("Sinif ID-sini daxil et: ");
            int id = int.Parse(Console.ReadLine());
            var classroom = _classrooms.FirstOrDefault(c => c.Id == id);

            if (classroom == null)
                throw new ClassroomNotFoundException("Sinif tapılmadı!");

            Console.WriteLine($" {classroom.Name} sinifinin telebeleri:");
            if (classroom.Students.Count == 0)
                Console.WriteLine("Telebe yoxdur.");
            else
                foreach (var s in classroom.Students)
                    Console.WriteLine($"{s.Id} - {s.Name} {s.Surname}");
        }

        public void DeleteStudent()
        {
            Console.Write("Silinecek telebenin ID-si: ");
            int id = int.Parse(Console.ReadLine());

            foreach (var c in _classrooms)
            {
                var student = c.Students.FirstOrDefault(s => s.Id == id);
                if (student != null)
                {
                    c.DeleteStudent(id);
                    FileHelper.Save(_classrooms);
                    return;
                }
            }

            throw new StudentNotFoundException("Telebe tapılmadı!");
        }
    }
}
