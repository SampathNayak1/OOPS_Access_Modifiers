using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PublicData
{
    public class Student
    {
        public int Id=1;
        public string Name="ABC";
        public int Age=20;

        public void Display()
        {
            Console.WriteLine($"Student Id : {Id}, Student Name : {Name}, Studnet Age: {Age}");
        } 
    }
    
}
