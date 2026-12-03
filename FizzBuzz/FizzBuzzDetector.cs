
using System;
using System.Text;

namespace FizzBuzz
{
    /// <summary>
    /// Handles replacing words with Fizz, Buzz, or FizzBuzz.
    /// </summary>
    public class FizzBuzzDetector
    {
        /// <summary>
        /// Replaces every third word with Fizz, every fifth word with Buzz,
        /// and every fifteenth word with FizzBuzz.
        /// </summary>
        /// <param name="str">The input string to process.</param>
        /// <returns>The modified string and the number of replacements.</returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown when the input string is null.
        /// </exception>
        /// <exception cref="ArgumentException">
        /// Thrown when the input length is less than 7 or greater than 100.
        /// </exception>
        public FizzBuzzResult getOverlappings(string str)
        {
            if (str == null)
                throw new ArgumentNullException(nameof(str));

            int inputLength = 0;

            foreach (char c in str)
            {
                if (c != '\r' && c != '\n')
                    inputLength++;
            }

            if (inputLength < 7 || inputLength > 100)
                throw new ArgumentException(
                    "Input length must be between 7 and 100 characters.",
                    nameof(str));

            StringBuilder result = new StringBuilder();

            int wordNumber = 0;
            int fizz = 0, buzz = 0, fizzBuzz = 0;

            for (int i = 0; i < str.Length;)
            {
                if (!char.IsLetterOrDigit(str[i]))
                {
                    result.Append(str[i]);
                    i++;
                    continue;
                }

                int start = i;

                while (i < str.Length && (char.IsLetterOrDigit(str[i]) || (str[i] == '\'' && i + 1 < str.Length && char.IsLetterOrDigit(str[i + 1]))))
                {
                    i++;
                }

                wordNumber++;

                if (wordNumber % 15 == 0)
                {
                    result.Append("FizzBuzz");
                    fizzBuzz++;
                }
                else if (wordNumber % 3 == 0)
                {
                    result.Append("Fizz");
                    fizz++;
                }
                else if (wordNumber % 5 == 0)
                {
                    result.Append("Buzz");
                    buzz++;
                }
                else
                {
                    result.Append(str.Substring(start, i - start));
                }
            }

            return new FizzBuzzResult
            {
                NewString = result.ToString(),
                FizzCount = fizz,
                BuzzCount = buzz,
                FizzBuzzCount = fizzBuzz
            };
        }
    }
}
