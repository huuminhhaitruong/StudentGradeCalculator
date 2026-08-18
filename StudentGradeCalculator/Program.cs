using GradeLogic;
using ReportFormatter;

Console.WriteLine("=== Student Grade Calculator ===");
Console.WriteLine();

Console.Write("Enter student name: ");
string studentName = Console.ReadLine() ?? "Student";

double mark1 = ReadMark("Enter Assignment 1 mark (0-100): ");
double mark2 = ReadMark("Enter Assignment 2 mark (0-100): ");
double mark3 = ReadMark("Enter Assignment 3 mark (0-100): ");

double average = GradeCalculator.CalculateAverage(mark1, mark2, mark3);

string grade = GradeCalculator.DetermineGrade(average);

Console.WriteLine();
string report = GradeReportFormatter.FormatResult(
    studentName,
    average,
    grade);

Console.WriteLine(report);

Console.WriteLine();
Console.WriteLine("Press any key to exit...");
Console.ReadKey();

static double ReadMark(string message)
{
    while (true)
    {
        Console.Write(message);

        if (double.TryParse(Console.ReadLine(), out double mark)
            && mark >= 0
            && mark <= 100)
        {
            return mark;
        }

        Console.WriteLine("Invalid mark. Please enter a value between 0 and 100.");
    }
}