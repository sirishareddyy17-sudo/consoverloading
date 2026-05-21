using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace consoverloading
{
    class student   //constructor overloading example ....in student class we are taking
                    //different parameters...

    {
        public int id;
        public string name;
        public string college;

        public student()
        {
            id = 1;
            name = "siri";
            college = "abc";
        }
        public student(int id,string name,string college)
        {
            this.id = id;
            this.name = name;
            this.college = college;
        }
        public student(string name,string college)
        {
            this.name = name;
            this.college = college;
        }
        public void display()
        {
            Console.WriteLine("student id is:" + id);
            Console.WriteLine("student name is:" + name);
            Console.WriteLine("student college is:" + college);

        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

            student stu = new student();
            stu.display();
            student stu1= new student(101,"anu","xyz");
            stu1.display();
            student stu2 = new student("anju", "and");
            stu2.display();
        }
    }
}
