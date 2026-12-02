using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace Inlämning_2
{
    class Student
    {
        public string Name { get; set; }
        public string Grade { get; set; }

        public Student(string name, string grade)
        {
            Name = name;
            Grade = grade;
        }
    }
    
    internal class Program
    {
        static void addStudent(List<Student> students, string name, string grade) 
        {
            Student newStudent = new Student(name, grade);
            students.Add(newStudent);
        }

        private int BetygtillVärde(string grade)
        {
            string omvandlad = grade.Trim().ToUpper();
            return omvandlad switch
            {
                "A" => 6,
                "B" => 5,
                "C" => 4,
                "D" => 3,
                "E" => 2,
                "F" => 1,
                _ => 5,
            };
        }
        
        
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            bool running = true;
            while (running == true) 
            {
                Console.WriteLine("meny");
                int.TryParse(Console.ReadLine(), out int menyval);
                if (menyval > 0 && menyval < 5) 
                {
                    switch (menyval)
                    {
                        case 1:
                            Console.WriteLine("namn");
                            string ElevNamn = Console.ReadLine();
                            Console.WriteLine("betyg");
                            string Betyg = Console.ReadLine();
                            addStudent(students, ElevNamn, Betyg);
                            break;

                        case 2:
                            if (students.Count == 0)
                            {
                                Console.WriteLine("Inga elever i listan ännu.");
                            }
                            else
                            {
                                foreach (Student elev in students)
                                {
                                    
                                    Console.WriteLine($"Namn: {elev.Name}, Betyg: {elev.Grade}");
                                }
                            }
                            break;

                        case 3:
                            break;

                        case 4:
                            running = false;
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("");
                }
            }
        }
    }
}
