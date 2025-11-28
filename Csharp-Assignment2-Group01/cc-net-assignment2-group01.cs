using System;

namespace Csharp_Assignment2_Group01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1) Concatenate first and last name (no return, prints)
            ConcatenateName("Alice", "Johnson");

            // 2) Convert C to F (returns double)
            double celsius = 25.0;
            double fahrenheit = CelsiusToFahrenheit(celsius);
            Console.WriteLine($"Celsius: {celsius} -> Fahrenheit: {fahrenheit:F2}");

            // 3) Convert F to C (returns double)
            double fValue = 77.0;
            double cValue = FahrenheitToCelsius(fValue);
            Console.WriteLine($"Fahrenheit: {fValue} -> Celsius: {cValue:F2}");

            // 4) Useful method of your choice
            // Example: compute BMI and print it
            PrintBMI(70.0, 1.75);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // 1) Concatenate first and last name (prints only)
        static void ConcatenateName(string firstName, string lastName)
        {
            string fullName = firstName + " " + lastName;
            Console.WriteLine("Full name: " + fullName);
        }

        // 2) Convert Celsius to Fahrenheit
        static double CelsiusToFahrenheit(double c)
        {
            return (c * 9.0 / 5.0) + 32.0;
        }

        // 3) Convert Fahrenheit to Celsius
        static double FahrenheitToCelsius(double f)
        {
            return (f - 32.0) * 5.0 / 9.0;
        }

        // 4) Useful custom method: print BMI
        static void PrintBMI(double weightKg, double heightMeters)
        {
            if (heightMeters <= 0)
            {
                Console.WriteLine("Invalid height for BMI calculation.");
                return;
            }

            double bmi = weightKg / (heightMeters * heightMeters);
            Console.WriteLine($"Weight: {weightKg} kg, Height: {heightMeters} m -> BMI: {bmi:F2}");
        }
    }
}
