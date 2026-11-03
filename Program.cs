using System;

namespace AttendanceTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Classroom Attendance Tracker!");

            int numStudents;
            while (true)
            {
                Console.Write("Enter the number of students: ");
                string? input = Console.ReadLine();

                if (int.TryParse(input, out numStudents) && numStudents > 0)
                {
                    break;
                }

                Console.WriteLine("Please enter a positive whole number.");
            }

            string[] studentNames = new string[numStudents];
            for (int i = 0; i < numStudents; i++)
            {
                while (true)
                {
                    Console.Write($"Enter name for student #{i + 1}: ");
                    string? name = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        studentNames[i] = name.Trim();
                        break;
                    }

                    Console.WriteLine("Student name cannot be empty.");
                }
            }

            int[,] attendance = new int[numStudents, 5];
            for (int i = 0; i < numStudents; i++)
            {
                Console.WriteLine($"\nAttendance for {studentNames[i]} (Y/N):");
                for (int day = 0; day < 5; day++)
                {
                    while (true)
                    {
                        Console.Write($"Day {day + 1}: ");
                        string? input = Console.ReadLine();

                        if (input is null)
                        {
                            throw new InvalidOperationException("Input ended before attendance entry was complete.");
                        }

                        string response = input.Trim().ToUpperInvariant();
                        if (response == "Y")
                        {
                            attendance[i, day] = 1;
                            break;
                        }

                        if (response == "N")
                        {
                            attendance[i, day] = 0;
                            break;
                        }

                        Console.WriteLine("Please enter Y or N.");
                    }
                }
            }

            int[] totals = new int[numStudents];
            int lowestAttendance = 5;

            Console.WriteLine("\n--- Attendance Summary ---");
            for (int i = 0; i < numStudents; i++)
            {
                for (int day = 0; day < 5; day++)
                {
                    totals[i] += attendance[i, day];
                }

                lowestAttendance = Math.Min(lowestAttendance, totals[i]);
                double average = totals[i] / 5.0;
                Console.WriteLine($"{studentNames[i]} attended {totals[i]}/5 days (Average: {average * 100:F1}%)");
                Console.WriteLine($"Attendance chart: {new string('*', totals[i])}");
            }

            Console.WriteLine("\nStudent(s) with perfect attendance:");
            bool hasPerfectAttendance = false;
            for (int i = 0; i < numStudents; i++)
            {
                if (totals[i] == 5)
                {
                    Console.WriteLine($"- {studentNames[i]}");
                    hasPerfectAttendance = true;
                }
            }

            if (!hasPerfectAttendance)
            {
                Console.WriteLine("None");
            }

            Console.WriteLine($"\nStudent(s) with the lowest attendance ({lowestAttendance}/5 days):");
            for (int i = 0; i < numStudents; i++)
            {
                if (totals[i] == lowestAttendance)
                {
                    Console.WriteLine($"- {studentNames[i]}");
                }
            }
        }
    }
}
