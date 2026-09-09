using Microsoft.Data.SqlClient;

class Program
{
    public const string ConnectionString =
        "Data Source=PLUTO11\\SQLEXPRESS;" +
        "Initial Catalog=CodeB;" +
        "Integrated Security=True;" +
        "TrustServerCertificate=True;";


    static SqlConnection CreateConnection()
    {
        SqlConnection connection = new SqlConnection(ConnectionString);

        connection.Open();

        return connection;
    }

    static void TestConnection()
    {
        using (SqlConnection connection = CreateConnection())
        {
            Console.WriteLine("Connection successful");
        }
    }

    static void AddStudent()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        Console.Write("Enter student age: ");
        int age = int.Parse(Console.ReadLine());


        using (SqlConnection connection = CreateConnection())
        {
            string query =
                "INSERT INTO Students (Name, Age) " +
                "VALUES (@Name, @Age)";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Age", age);

                command.ExecuteNonQuery();
            }
        }

        Console.WriteLine("Student added successfully");
    }


    static void GetAllStudents()
    {
        using (SqlConnection connection = CreateConnection())
        {
            string query =
                "SELECT Id, Name, Age FROM Students";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                using (SqlDataReader reader =
                       command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string name = reader["Name"].ToString();
                        int age = (int)reader["Age"];

                        Console.WriteLine(
                            $"{id} {name} {age}"
                        );
                    }
                }
            }
        }
    }


    static void SearchStudent()
    {
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();


        using (SqlConnection connection = CreateConnection())
        {
            string query =
                "SELECT Id, Name, Age " +
                "FROM Students " +
                "WHERE Name = @Name";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Name", name);


                using (SqlDataReader reader =
                       command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string studentName =
                            reader["Name"].ToString();
                        int age = (int)reader["Age"];


                        Console.WriteLine(
                            $"{id} {studentName} {age}"
                        );
                    }
                    else
                    {
                        Console.WriteLine(
                            "Student not found"
                        );
                    }
                }
            }
        }
    }


    static void UpdateStudent()
    {
        Console.Write("Enter student id: ");
        int id = int.Parse(Console.ReadLine());


        Console.Write("Enter new age: ");
        int age = int.Parse(Console.ReadLine());


        using (SqlConnection connection = CreateConnection())
        {
            string query =
                "UPDATE Students " +
                "SET Age = @Age " +
                "WHERE Id = @Id";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Age", age);
                command.Parameters.AddWithValue("@Id", id);


                int rows = command.ExecuteNonQuery();


                if (rows > 0)
                {
                    Console.WriteLine(
                        "Student updated successfully"
                    );
                }
                else
                {
                    Console.WriteLine(
                        "Student not found"
                    );
                }
            }
        }
    }


    static void DeleteStudent()
    {
        Console.Write("Enter student id: ");
        int id = int.Parse(Console.ReadLine());


        using (SqlConnection connection = CreateConnection())
        {
            string query =
                "DELETE FROM Students " +
                "WHERE Id = @Id";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);


                int rows = command.ExecuteNonQuery();


                if (rows > 0)
                {
                    Console.WriteLine(
                        "Student deleted"
                    );
                }
                else
                {
                    Console.WriteLine(
                        "Student not found"
                    );
                }
            }
        }
    }


    static void Pagination()
    {
        Console.Write("Enter page number: ");
        int page = int.Parse(Console.ReadLine());


        int pageSize = 3;


        int offset = (page - 1) * pageSize;


        using (SqlConnection connection = CreateConnection())
        {
            string query = @"
                SELECT Id, Name, Age
                FROM Students
                ORDER BY Id
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY
            ";


            using (SqlCommand command =
                   new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "@Offset",
                    offset
                );

                command.Parameters.AddWithValue(
                    "@PageSize",
                    pageSize
                );


                using (SqlDataReader reader =
                       command.ExecuteReader())
                {
                    Console.WriteLine(
                        $"Page {page}"
                    );


                    while (reader.Read())
                    {
                        int id = (int)reader["Id"];
                        string name =
                            reader["Name"].ToString();
                        int age = (int)reader["Age"];


                        Console.WriteLine(
                            $"{id} {name} {age}"
                        );
                    }
                }
            }
        }
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("==============================");
            Console.WriteLine("     STUDENT MANAGEMENT");
            Console.WriteLine("==============================");

            Console.WriteLine("1. Test Connection");
            Console.WriteLine("2. Add Student");
            Console.WriteLine("3. Get All Students");
            Console.WriteLine("4. Search Student");
            Console.WriteLine("5. Update Student");
            Console.WriteLine("6. Delete Student");
            Console.WriteLine("7. Pagination");
            Console.WriteLine("0. Exit");

            Console.WriteLine("==============================");

            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            Console.WriteLine();


            switch (choice)
            {
                case "1":
                    TestConnection();
                    break;


                case "2":
                    AddStudent();
                    break;


                case "3":
                    GetAllStudents();
                    break;


                case "4":
                    SearchStudent();
                    break;


                case "5":
                    UpdateStudent();
                    break;


                case "6":
                    DeleteStudent();
                    break;


                case "7":
                    Pagination();
                    break;


                case "0":
                    return;


                default:
                    Console.WriteLine(
                        "Yanlış seçim!"
                    );
                    break;
            }
        }
    }
}