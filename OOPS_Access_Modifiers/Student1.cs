

using EmployeeLibrary;
using PublicData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPS_Access_Modifiers
{
    public class AccessData
    {

        internal class Student1
        {
            static void Main(string[] args)
            {
                Student obj=new Student();
                Console.WriteLine("Student Details are : ");
                Console.WriteLine("Student Id is : " + obj.Id);
                Console.WriteLine("Student Name is : " + obj.Name);
                Console.WriteLine("Studnet Age is : " +obj.Age);
                obj.Display();

                
                Employee obj2 = new Employee();

                Console.WriteLine("Employee Details are :");
                obj2.EmpDisplay();


            }

        }
    }
}