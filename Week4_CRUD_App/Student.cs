
namespace Week4_CRUD_App
{
    public class Student
    {
        public int StudentId { get; private set; }
        public string FullName { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }

        public Student(string fullName, string course, int yearLevel)
        {
            FullName = fullName;
            Course = course;
            YearLevel = yearLevel;
        }

        public Student(int studentId, string fullName, string course, int yearLevel)
        {
            StudentId = studentId;
            FullName = fullName;
            Course = course;
            YearLevel = yearLevel;
        }
    }
}
