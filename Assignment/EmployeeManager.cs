using System.Collections.Generic;
using Assignment.Persistence;


namespace Assignment
{
    public class EmployeeManager :IEmployeeStore
    {
        private Dictionary<string, Employee> employees;

        public EmployeeManager()
        {
            this.employees = new Dictionary<string, Employee>();
        }

        public void AddEmployee(Employee e)
        {
            employees.Add(e.EmpName, e);
        }

        public Employee FindEmployee(string EmpName)
        {
            try
            {
                return employees[EmpName];
            }
            catch (KeyNotFoundException)
            {
                return null;
            }
        }
    }
}
