using System;
using System.Linq;

namespace Assignment_10._2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] cities = { "ROME", "LONDON", "NAIROBI", "CALIFORNIA",
                                "ZURICH", "NEW DELHI", "AMSTERDAM", "ABU DHABI", "PARIS" };

            // Input characters
            Console.Write("Input starting character: ");
            char start = Convert.ToChar(Console.ReadLine().ToUpper());

            Console.Write("Input ending character: ");
            char end = Convert.ToChar(Console.ReadLine().ToUpper());

            // Find city with given start and end characters
            var result = (from city in cities
                          where city.StartsWith(start) && city.EndsWith(end)
                          select city).FirstOrDefault();

            if (result != null)
                Console.WriteLine($"The city starting with {start} and ending with {end} is : {result}");
            else
                Console.WriteLine("No city found.");
        }
    }
}
