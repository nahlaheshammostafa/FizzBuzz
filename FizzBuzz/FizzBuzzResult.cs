
namespace FizzBuzz
{
    /// <summary>
    /// Stores the result of the FizzBuzz operation.
    /// </summary>
    public class FizzBuzzResult
    {
        /// <summary>
        /// Gets or sets the string after replacing the words.
        /// </summary>
        public string NewString { get; set; }

        /// <summary>
        /// Gets or sets the number of words replaced with Fizz.
        /// </summary>
        public int FizzCount { get; set; }

        /// <summary>
        /// Gets or sets the number of words replaced with Buzz.
        /// </summary>
        public int BuzzCount { get; set; }

        /// <summary>
        /// Gets or sets the number of words replaced with FizzBuzz.
        /// </summary>
        public int FizzBuzzCount { get; set; }
    }
}
