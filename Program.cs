using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practical_01
{
    public class Program
    {
        static void Main(string[] args)
        {

            student s = new student();

            s.FeesEligible(); s.Dispalydata();

            Console.ReadLine();

        }

        public class student
        {
            public int Grno; public int Enno; public string name; public string course; public int sem;

            private int fees;
            private int scholarship = 5000; private string eligible;


            public student()
            {

                Console.WriteLine("************************************");

                Console.WriteLine("	Admission Form	"); Console.WriteLine("************************************\n");

                Console.WriteLine("Enter your GR No: "); Grno = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\nEnter your En.NO: "); Enno = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\nEnter your Full Name: "); name = Console.ReadLine();

                Console.WriteLine("\nEnter your Course: "); course = Console.ReadLine();

                Console.WriteLine("\nEnter your Sem: "); sem = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("\nEnter your Fees: "); fees = Convert.ToInt32(Console.ReadLine());


            }

            public void FeesEligible()
            {


                if (fees <= 50000)
                {

                    eligible = "Eligible"; fees = fees - scholarship;
                }
                else
                {
                    eligible = " Not Eligible";

                }

            }

            public void Dispalydata()
            {

                Console.WriteLine("\n************************************"); 
                Console.WriteLine      ("Student Registration Successfully!!!"); 
                Console.WriteLine("************************************\n");

                Console.WriteLine("\nStudent Details :\n");

                Console.WriteLine("Student GR no : " + Grno); 
                Console.WriteLine("Student E  no : " + Enno); 
                Console.WriteLine("Student Full name : " + name); 
                Console.WriteLine("Student Course : " + course); 
                Console.WriteLine("Student sem : " + sem); 
                Console.WriteLine("Student Fees : " + fees);

                Console.WriteLine("Student for Scholarship : " + eligible);

            }
        }
    }

}
