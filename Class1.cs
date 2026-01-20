using System;
//we will implement a class StudentResultCalculator with methods to calculate total marks, average marks, and grade based on the average.
//The class will also include validation to ensure that the marks are within a valid range (0-100).
namespace StudentManagement
{
    public class StudentResultCalculator
    {
        public int CalculateTotal(int m1, int m2, int m3)
        {
            ValidateMarks(m1, m2, m3);
            return m1 + m2 + m3;
        }

        public double CalculateAverage(int m1, int m2, int m3)
        {
            ValidateMarks(m1, m2, m3);
            return (m1 + m2 + m3) / 3.0;
        }

        public string CalculateGrade(int m1, int m2, int m3)
        {
            double average = CalculateAverage(m1, m2, m3);

            if (average >= 80)
                return "A";
            else if (average >= 60)
                return "B";
            else if (average >= 40)
                return "C";
            else
                return "Fail";
        }

        private void ValidateMarks(int m1, int m2, int m3)
        {
            int[] marks = { m1, m2, m3 };

            foreach (int mark in marks)
            {
                if (mark < 0 || mark > 100)
                {
                    throw new ArgumentException("Marks must be between 0 and 100");
                }
            }
        }
    }
}
