using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            s1.getStudentDetails();
            s1.displayStudentDetails();
            Console.ReadKey();
        }
    }

    public class Student
    {
        public int std_grno;
        public String std_name;
        public String std_course;
        public int std_sem;
        private double std_fees;
        private const double std_scholarship = 0.10;
        private bool IsScholarshipEligible;
        public Student()
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Student object successsfully created ! ");
            Console.WriteLine("---------------------------------------");
        }
        public void getStudentDetails()
        {
            Console.Write("Enter the GR Number of Student : ");
            std_grno = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the name of Student : ");
            std_name = Console.ReadLine();
            Console.Write("Enter the course of Student : ");
            std_course = Console.ReadLine();
            Console.Write("Enter the semester of Student : ");
            std_sem = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the fees of Student : ");
            std_fees = Convert.ToDouble(Console.ReadLine());
        }
        public void isEligible(double fees)
        {
            if(fees <= 50000)
            {
                fees = fees - (fees * std_scholarship);
                Console.WriteLine("Net Amount : " + fees);
                IsScholarshipEligible = true;
                Console.WriteLine("Scholarship Eligibility : " + IsScholarshipEligible);
            }
            else
            {
                Console.WriteLine("Net Amount : " + fees);
                IsScholarshipEligible = false;
                Console.WriteLine("Scholarship Eligibility : " + IsScholarshipEligible);
            }
        }

        public void displayStudentDetails()
        {
            Console.WriteLine("---------------------------------------");
            Console.WriteLine("Student Details : ");
            Console.WriteLine("Student Name : " + std_name);
            Console.WriteLine("Student GR Number : " + std_grno);
            Console.WriteLine("Student Details : " + std_course);
            Console.WriteLine("Student Details : " + std_sem);
            isEligible(std_fees);
        }
    }
}
