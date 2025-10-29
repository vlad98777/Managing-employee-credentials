using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Уч_задание_1
{
    using System;
    using System.Collections.Generic;
    using System.Data.SQLite;
    using System.IO;

    namespace Уч_задание_1
    {
        public class DatabaseManager
        {
            private string connectionString;

            public DatabaseManager()
            {
                string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "employees.db");
                connectionString = $"Data Source={dbPath};Version=3;";
                InitializeDatabase();
            }

            private void InitializeDatabase()
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS Employees (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FirstName TEXT NOT NULL,
                        LastName TEXT NOT NULL,
                        MiddleName TEXT,
                        BirthDate TEXT NOT NULL,
                        Address TEXT,
                        Department TEXT,
                        AboutMe TEXT
                    )";

                    using (SQLiteCommand command = new SQLiteCommand(createTableQuery, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                }
            }

            public int AddEmployee(Employee employee)
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string insertQuery = @"
                    INSERT INTO Employees (FirstName, LastName, MiddleName, BirthDate, Address, Department, AboutMe)
                    VALUES (@FirstName, @LastName, @MiddleName, @BirthDate, @Address, @Department, @AboutMe);
                    SELECT last_insert_rowid();";

                    using (SQLiteCommand command = new SQLiteCommand(insertQuery, connection))
                    {
                        command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                        command.Parameters.AddWithValue("@LastName", employee.LastName);
                        command.Parameters.AddWithValue("@MiddleName", employee.MiddleName ?? string.Empty);
                        command.Parameters.AddWithValue("@BirthDate", employee.BirthDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Address", employee.Address ?? string.Empty);
                        command.Parameters.AddWithValue("@Department", employee.Department ?? string.Empty);
                        command.Parameters.AddWithValue("@AboutMe", employee.AboutMe ?? string.Empty);

                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }

            public List<Employee> GetAllEmployees()
            {
                List<Employee> employees = new List<Employee>();

                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string selectQuery = "SELECT * FROM Employees ORDER BY LastName, FirstName";

                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                employees.Add(new Employee
                                {
                                    Id = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    LastName = reader.GetString(2),
                                    MiddleName = reader.GetString(3),
                                    BirthDate = DateTime.Parse(reader.GetString(4)),
                                    Address = reader.GetString(5),
                                    Department = reader.GetString(6),
                                    AboutMe = reader.GetString(7)
                                });
                            }
                        }
                    }
                }

                return employees;
            }

            public Employee GetEmployeeById(int id)
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string selectQuery = "SELECT * FROM Employees WHERE Id = @Id";

                    using (SQLiteCommand command = new SQLiteCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Employee
                                {
                                    Id = reader.GetInt32(0),
                                    FirstName = reader.GetString(1),
                                    LastName = reader.GetString(2),
                                    MiddleName = reader.GetString(3),
                                    BirthDate = DateTime.Parse(reader.GetString(4)),
                                    Address = reader.GetString(5),
                                    Department = reader.GetString(6),
                                    AboutMe = reader.GetString(7)
                                };
                            }
                        }
                    }
                }

                return null;
            }

            public bool UpdateEmployee(Employee employee)
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string updateQuery = @"
                    UPDATE Employees 
                    SET FirstName = @FirstName, 
                        LastName = @LastName, 
                        MiddleName = @MiddleName, 
                        BirthDate = @BirthDate, 
                        Address = @Address, 
                        Department = @Department, 
                        AboutMe = @AboutMe
                    WHERE Id = @Id";

                    using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", employee.Id);
                        command.Parameters.AddWithValue("@FirstName", employee.FirstName);
                        command.Parameters.AddWithValue("@LastName", employee.LastName);
                        command.Parameters.AddWithValue("@MiddleName", employee.MiddleName ?? string.Empty);
                        command.Parameters.AddWithValue("@BirthDate", employee.BirthDate.ToString("yyyy-MM-dd"));
                        command.Parameters.AddWithValue("@Address", employee.Address ?? string.Empty);
                        command.Parameters.AddWithValue("@Department", employee.Department ?? string.Empty);
                        command.Parameters.AddWithValue("@AboutMe", employee.AboutMe ?? string.Empty);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }

            public bool DeleteEmployee(int id)
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string deleteQuery = "DELETE FROM Employees WHERE Id = @Id";

                    using (SQLiteCommand command = new SQLiteCommand(deleteQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
        }
    }
}