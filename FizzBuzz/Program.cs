
using FizzBuzz;
using System.Text;

StringBuilder fullInput = new StringBuilder();
string line;

while (!string.IsNullOrEmpty(line = Console.ReadLine()))
{
    fullInput.AppendLine(line);
}

string input = fullInput.ToString();

FizzBuzzDetector detector = new FizzBuzzDetector();
FizzBuzzResult result = detector.getOverlappings(input);

Console.WriteLine("\nOutput string:");
Console.WriteLine(result.NewString);

Console.WriteLine($"Fizz count: {result.FizzCount}");
Console.WriteLine($"Buzz count: {result.BuzzCount}");
Console.WriteLine($"FizzBuzz count: {result.FizzBuzzCount}");

Console.WriteLine($"Total count: {result.FizzCount + result.BuzzCount + result.FizzBuzzCount}");
