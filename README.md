# FizzBuzz

## About the Project

This is a simple C# console application that replaces words in a given text based on their position.

The rules are:
- Every 3rd word is replaced with `Fizz`.
- Every 5th word is replaced with `Buzz`.
- Every 15th word is replaced with `FizzBuzz`.

The application also counts how many times each replacement occurs.

## How It Works

The application processes the input word by word.

- Only alphanumeric words are counted.
- Punctuation and whitespace are preserved in the output.
- Words containing an apostrophe, such as `It's`, are treated as one word.
- The input must be between 7 and 100 characters.
- Null input is not allowed.

## Project Structure

- `FizzBuzzDetector.cs`: Contains the main FizzBuzz logic.
- `FizzBuzzResult.cs`: Stores the output string and replacement counts.
- `Program.cs`: Reads the input and displays the result.
- `FizzBuzz.Tests`: Contains unit tests for the main scenarios.

## Example

**Input:**

```text
Mary had a little lamb
Little lamb, little lamb
Mary had a little lamb
It's fleece was white as snow
```

**Output:**

```text
Mary had Fizz little Buzz
Fizz lamb, little Fizz
Buzz had Fizz little lamb
FizzBuzz fleece was Fizz as Buzz
```

**Count:** 9

- Fizz: 5
- Buzz: 3
- FizzBuzz: 1

## Running the Application

Run the following command from the project directory:

```bash
dotnet run
```

Enter the text you want to process. Press Enter on an empty line to finish the input.

## Running Unit Tests

The project uses xUnit for unit testing.

Run the tests using:

```bash
dotnet test
```

The tests cover word replacement, punctuation, contractions, input validation, and the provided example.

## Technologies

- C#
- .NET
- xUnit
