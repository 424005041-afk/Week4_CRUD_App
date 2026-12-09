
using System;
using System.Data;
using Microsoft.Data.SqlClient;

string connectionString =
    @"Server=(localdb)\MSSQLLocalDB;Database=Week4StudentDB;Integrated Security=True;";

Console.WriteLine("STUDENT RECORDS MANAGEMENT");
Console.WriteLine("--------------------------");

while (true)
{
    Console.WriteLine("\n1. Add Student");
    Console.WriteLine("2. View All Students");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.WriteLine("5. Exit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddStudent();
            break;

        case "2":
            GetAllStudents();
            break;

        case "3":
            UpdateStudent();
            break;

        case "4":
            DeleteStudent();
            break;

        case "5":
            return;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

// ADD STUDENT
void AddStudent()
{
    Console.WriteLine("\nADD STUDENT");

    Console.Write("Enter full name: ");
    string name = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
    {
        Console.WriteLine("Invalid name. Please enter a name up to 100 characters.");
        return;
    }

    Console.Write("Enter course: ");
    string course = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(course) || course.Trim().Length > 20)
    {
        Console.WriteLine("Invalid course. Please enter a course up to 20 characters.");
        return;
    }

    Console.Write("Enter year level (1-4): ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int year))
    {
        Console.WriteLine("Year level must be a number.");
        return;
    }

    if (year < 1 || year > 4)
    {
        Console.WriteLine("Year level must be from 1 to 4.");
        return;
    }

    try
    {
        using (SqlConnection connection =
               new SqlConnection(connectionString))
        {
            string query = @"INSERT INTO Students
                             (FullName, Course, YearLevel)
                             VALUES (@FullName, @Course, @YearLevel)";

            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@FullName", SqlDbType.NVarChar, 100).Value = name.Trim();

                command.Parameters.Add(
                    "@Course", SqlDbType.NVarChar, 20).Value = course.Trim();

                command.Parameters.Add(
                    "@YearLevel", SqlDbType.Int).Value = year;

                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows > 0)
                {
                    Console.WriteLine("Student added successfully.");
                }
                else
                {
                    Console.WriteLine("No student was added.");
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Please try again.");
    }
}

// VIEW ALL STUDENTS
void GetAllStudents()
{
    Console.WriteLine("\nSTUDENT RECORDS");

    try
    {
        using (SqlConnection connection =
               new SqlConnection(connectionString))
        {
            string query = "SELECT * FROM Students ORDER BY StudentId";

            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine(
                            "ID: " + reader["StudentId"] +
                            " | Name: " + reader["FullName"] +
                            " | Course: " + reader["Course"] +
                            " | Year: " + reader["YearLevel"]);
                    }
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Please try again.");
    }
}

// UPDATE STUDENT
void UpdateStudent()
{
    Console.WriteLine("\nUPDATE STUDENT");

    Console.Write("Enter student ID: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int id) || id <= 0)
    {
        Console.WriteLine("Enter a valid student ID.");
        return;
    }

    Console.Write("Enter new full name: ");
    string name = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 100)
    {
        Console.WriteLine("Invalid name.");
        return;
    }

    Console.Write("Enter new course: ");
    string course = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(course) || course.Trim().Length > 20)
    {
        Console.WriteLine("Invalid course.");
        return;
    }

    Console.Write("Enter new year level (1-4): ");
    string yearInput = Console.ReadLine() ?? "";

    if (!int.TryParse(yearInput, out int year) ||
        year < 1 || year > 4)
    {
        Console.WriteLine("Invalid year level. Enter 1 to 4.");
        return;
    }

    try
    {
        using (SqlConnection connection =
               new SqlConnection(connectionString))
        {
            string query = @"UPDATE Students
                             SET FullName = @FullName,
                                 Course = @Course,
                                 YearLevel = @YearLevel
                             WHERE StudentId = @StudentId";

            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@FullName", SqlDbType.NVarChar, 100).Value = name.Trim();

                command.Parameters.Add(
                    "@Course", SqlDbType.NVarChar, 20).Value = course.Trim();

                command.Parameters.Add(
                    "@YearLevel", SqlDbType.Int).Value = year;

                command.Parameters.Add(
                    "@StudentId", SqlDbType.Int).Value = id;

                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows > 0)
                {
                    Console.WriteLine("Student updated successfully.");
                }
                else
                {
                    Console.WriteLine("Student ID not found.");
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Please try again.");
    }
}

// DELETE STUDENT
void DeleteStudent()
{
    Console.WriteLine("\nDELETE STUDENT");

    Console.Write("Enter student ID: ");
    string input = Console.ReadLine() ?? "";

    if (!int.TryParse(input, out int id) || id <= 0)
    {
        Console.WriteLine("Enter a valid student ID.");
        return;
    }

    try
    {
        using (SqlConnection connection =
               new SqlConnection(connectionString))
        {
            string query =
                "DELETE FROM Students WHERE StudentId = @StudentId";

            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.Add(
                    "@StudentId", SqlDbType.Int).Value = id;

                connection.Open();

                int rows = command.ExecuteNonQuery();

                if (rows > 0)
                {
                    Console.WriteLine("Student deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Student ID not found.");
                }
            }
        }
    }
    catch (SqlException)
    {
        Console.WriteLine("Database error. Please try again.");
    }
}
