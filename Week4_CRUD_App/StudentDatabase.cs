
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD_App
{
    public class StudentDatabase
    {
        private readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4StudentDB;Integrated Security=True;";

        // ADD STUDENT
        public bool AddStudent(Student student)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Students
                    (FullName, Course, YearLevel)
                    VALUES (@FullName, @Course, @YearLevel)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;

                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // VIEW ALL STUDENTS
        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"SELECT StudentId, FullName, Course, YearLevel
                                 FROM Students ORDER BY StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student(
                                Convert.ToInt32(reader["StudentId"]),
                                reader["FullName"].ToString() ?? "",
                                reader["Course"].ToString() ?? "",
                                Convert.ToInt32(reader["YearLevel"])
                            );

                            students.Add(student);
                        }
                    }
                }
            }

            return students;
        }

        // UPDATE STUDENT
        public bool UpdateStudent(Student student)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students
                    SET FullName = @FullName,
                        Course = @Course,
                        YearLevel = @YearLevel
                    WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = student.FullName;
                    command.Parameters.Add("@Course", SqlDbType.NVarChar, 20).Value = student.Course;
                    command.Parameters.Add("@YearLevel", SqlDbType.Int).Value = student.YearLevel;
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = student.StudentId;

                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // DELETE STUDENT
        public bool DeleteStudent(int studentId)
        {
            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId = @StudentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@StudentId", SqlDbType.Int).Value = studentId;

                    connection.Open();
                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
