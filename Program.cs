using System;

namespace DCIT318_Assignment1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select an application:");
            Console.WriteLine("1. Grade Calculator");
            Console.WriteLine("2. Ticket Price Calculator");
            Console.WriteLine("3. Triangle Type Identifier");
            Console.Write("Enter your choice (1-3): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GradeCalculator();
                    break;
                case "2":
                    TicketPriceCalculator();
                    break;
                case "3":
                    TriangleTypeIdentifier();
                    break;
                default:
                    Console.WriteLine("Invalid selection.");
                    break;
            }
        }

        // 1. Grade Calculator
        static void GradeCalculator()
        {
            Console.Write("Enter numerical grade (0 - 100): ");
            int grade = int.Parse(Console.ReadLine());

            if (grade >= 90)
                Console.WriteLine("Grade: A");
            else if (grade >= 80)
                Console.WriteLine("Grade: B");
            else if (grade >= 70)
                Console.WriteLine("Grade: C");
            else if (grade >= 60)
                Console.WriteLine("Grade: D");
            else
                Console.WriteLine("Grade: F");
        }

        // 2. Ticket Price Calculator
        static void TicketPriceCalculator()
        {
            Console.Write("Enter your age: ");
            int age = int.Parse(Console.ReadLine());

            if (age <= 12 || age >= 65)
                Console.WriteLine("Ticket Price: GHC7");
            else
                Console.WriteLine("Ticket Price: GHC10");
        }

        // 3. Triangle Type Identifier
        static void TriangleTypeIdentifier()
        {
            Console.Write("Enter side A: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Enter side B: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Enter side C: ");
            double c = double.Parse(Console.ReadLine());

            if (a == b && b == c)
                Console.WriteLine("Triangle Type: Equilateral");
            else if (a == b || b == c || a == c)
                Console.WriteLine("Triangle Type: Isosceles");
            else
                Console.WriteLine("Triangle Type: Scalene");
        }
    }
}
