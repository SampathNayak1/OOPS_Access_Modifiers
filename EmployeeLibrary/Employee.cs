using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeLibrary
{
    public class Employee
    {
        public int Id=1;
        public string name = "Sam";
        public int Age = 25;

        public void EmpDisplay()
        {
            Console.WriteLine($"Employee Id : {Id}, Employee Name : {name}, EMployee Age : {Age}");
        }
    }
}
