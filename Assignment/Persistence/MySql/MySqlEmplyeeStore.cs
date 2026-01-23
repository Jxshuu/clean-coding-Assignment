using MySql.Data.MySqlClient;

namespace Assignment.Persistence.MySql
{
    public class MySqlEmployeeStore : MySqlDatabaseGateway, IEmployeeStore
    {
        public void AddEmployee(Employee e)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                "INSERT INTO employees(name) VALUES (@name)", conn);
            cmd.Parameters.AddWithValue("@name", e.EmpName);
            cmd.ExecuteNonQuery();
        }

        public Employee FindEmployee(string name)
        {
            using var conn = GetConnection();
            using var cmd = new MySqlCommand(
                "SELECT name FROM employees WHERE name = @name", conn);
            cmd.Parameters.AddWithValue("@name", name);

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? new Employee(reader.GetString(0)) : null;
        }
    }
}
