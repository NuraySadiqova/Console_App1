namespace Console_App1.Services
{
    public interface IDataService
    {
        void CreateClassroom();
        void CreateStudent();
        void ShowAllStudents();
        void ShowStudentsByClassroom();
        void DeleteStudent();
    }
}

