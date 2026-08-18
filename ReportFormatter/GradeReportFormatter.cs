namespace ReportFormatter
{
    public static class GradeReportFormatter
    {
        public static string FormatResult(
            string studentName,
            double average,
            string grade)
        {
            return
                $"=== Result ===\n" +
                $"Student: {studentName}\n" +
                $"Average Mark: {average:F2}\n" +
                $"Grade: {grade}";
        }
    }
}