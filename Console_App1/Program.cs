
using System;
using Console_App1.Services;
using Console_App1.Exceptions;

namespace Console_App1
{
    class Program
    {
        static void Main(string[] args)
        {
            IDataService service = new DataService();

            while (true)
            {
                Console.WriteLine("1. Sinif yarat");
                Console.WriteLine("2. Telebe yarat");
                Console.WriteLine("3. Bütün telebeleri göster");
                Console.WriteLine("4. Sinifdeki telebeleri göster");
                Console.WriteLine("5. Telebe sil");
                Console.WriteLine("0. Çıxış");
                Console.Write("Seçim: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": service.CreateClassroom(); break;
                        case "2": service.CreateStudent(); break;
                        case "3": service.ShowAllStudents(); break;
                        case "4": service.ShowStudentsByClassroom(); break;
                        case "5": service.DeleteStudent(); break;
                        case "0": return;
                        default: Console.WriteLine("Yanlış seçim!"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Xeta: {ex.Message}");
                }
            }
        }
    }
}

