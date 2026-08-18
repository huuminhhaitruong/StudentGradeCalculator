namespace GradeLogic
{
    public static class GradeCalculator
    {
        public static double CalculateAverage(
            double mark1,
            double mark2,
            double mark3)
        {
            return (mark1 + mark2 + mark3) / 3.0;
        }

        public static string DetermineGrade(double average)
        {
            if (average >= 80)
                return "High Distinction";
            else if (average >= 70)
                return "Distinction";
            else if (average >= 60)
                return "Credit";
            else if (average >= 50)
                return "Pass";
            else
                return "Fail";
        }
    }
}