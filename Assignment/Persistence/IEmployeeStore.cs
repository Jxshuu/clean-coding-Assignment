using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment.Persistence
{
    public interface IEmployeeStore
    {
        void AddEmployee(Employee e);
        Employee FindEmployee(string name);
    }
}
