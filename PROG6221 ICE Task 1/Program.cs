using System;

namespace PROG6221_ICE_Task_1
{
    public class Course
    {
        private int grade;

        public int Grade
        {
            get { return grade; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    grade = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Grade must be between 0 and 100.");
                }
            }
        }

        public bool IsPass
        {
            get { return grade >= 50; }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course();

            Console.Write("Enter your grade: ");
            int inputGrade = int.Parse(Console.ReadLine());

            course.Grade = inputGrade;

            Console.WriteLine("Your grade is: " + course.Grade);
            Console.WriteLine("Pass status: " + course.IsPass);
        }
    }
}