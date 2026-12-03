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

        static int BetygtillVärde(string grade)
        {
            Dictionary<string, int> BetygTabell = new Dictionary<string, int>()
            {
                { "A", 6 },
                { "B", 5 },
                { "C", 4 },
                { "D", 3 },
                { "E", 2 },
                { "F", 1 },
            };
            string omvandlad = grade.Trim().ToUpper();
            if (BetygTabell.ContainsKey(omvandlad)) 
            { 
                return BetygTabell[omvandlad];
            }
            else
            {
                return 0;
            }
        }

        static void SortbyGrade(List<Student> elever) 
        {
            int n = elever.Count;

            for (int i = 0; i < n - 1; i++) 
            {
                for (int j = 0; j < n - 1; j++)
                {
                    int nuvarandeBetyg = BetygtillVärde(elever[j].Grade);
                    int nästaBetyg = BetygtillVärde(elever[j + 1].Grade);

                    if(nuvarandeBetyg < nästaBetyg)
                    {
                        Student temp = elever[j];
                        elever[j] = elever[j + 1];
                        elever[j + 1] = temp;
                    }
                }
            }
        }
        
        
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            bool running = true;
            while (running == true) 
            {
                Console.WriteLine("\nVad vill du göra:" + "\n[1]: Lägga till en ny elev." + "\n[2]: Skriva ut alla elever." + "\n[3]: Sortera elever utifrån betyg." + "\n[4]: Avsluta program.");
                int.TryParse(Console.ReadLine(), out int menyval);
                if (menyval > 0 && menyval < 5) 
                {
                    switch (menyval)
                    {
                        case 1:
                            Console.WriteLine("Var snäll att skriva in namn på eleven:");
                            string ElevNamn = Console.ReadLine();
                            Console.WriteLine("Var snäll att ange elevens betyg: OBS Ett värde mellan A-F!");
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
                            SortbyGrade(students);
                            Console.WriteLine("Alla elever där deras betyg har bilit sorterad från bäst betyg till sämst:");
                            foreach(Student elev in students)
                            {
                                Console.WriteLine("\n"+ elev.Name + ": " + elev.Grade);
                            }
                            break;

                        case 4:
                            running = false;
                            Console.WriteLine("Tack för att du använde programmet! \n Tryck på Enter för att avsluta!");
                            Console.ReadLine();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Skriv anting 1, 2, 3 eller 4!");
                }
            }
        }
    }
}
