
using System;
using Xunit;
using FizzBuzz;

namespace FizzBuzz.Tests
{
    /// <summary>
    /// Contains tests for the FizzBuzzDetector class.
    /// </summary>
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector = new FizzBuzzDetector();

        /// <summary>
        /// Checks that every third word is replaced with Fizz.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldReplaceEveryThirdWordWithFizz()
        {
            // Arrange
            string input = "one two three four five six";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal("one two Fizz four Buzz Fizz", result.NewString);
            Assert.Equal(2, result.FizzCount);
            Assert.Equal(1, result.BuzzCount);
        }

        /// <summary>
        /// Checks that every fifth word is replaced with Buzz.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldReplaceEveryFifthWordWithBuzz()
        {
            // Arrange
            string input = "one two three four five six seven eight nine ten";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal("one two Fizz four Buzz Fizz seven eight Fizz Buzz", result.NewString);
            Assert.Equal(3, result.FizzCount);
            Assert.Equal(2, result.BuzzCount);
        }

        /// <summary>
        /// Checks that every fifteenth word is replaced with FizzBuzz.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldReplaceFifteenthWordWithFizzBuzz()
        {
            // Arrange
            string input = "one two three four five six seven eight nine ten eleven twelve thirteen fourteen fifteen";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal(1, result.FizzBuzzCount);
            Assert.Contains("FizzBuzz", result.NewString);
        }

        /// <summary>
        /// Checks that punctuation and spaces remain unchanged.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldPreservePunctuationAndSpaces()
        {
            // Arrange
            string input = "one, two! three.";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal("one, two! Fizz.", result.NewString);
        }

        /// <summary>
        /// Checks that contractions are counted as one word.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldCountContractionsAsOneWord()
        {
            // Arrange
            string input = "one two It's four";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal("one two Fizz four", result.NewString);
        }

        /// <summary>
        /// Checks that null input throws an exception.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldThrowExceptionWhenInputIsNull()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(
                () => _detector.getOverlappings(null));
        }

        /// <summary>
        /// Checks that input shorter than 7 characters is rejected.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldThrowExceptionWhenInputIsTooShort()
        {
            // Arrange
            string input = "Hello";

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => _detector.getOverlappings(input));
        }

        /// <summary>
        /// Checks that input longer than 100 characters is rejected.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldThrowExceptionWhenInputIsTooLong()
        {
            // Arrange
            string input = new string('a', 101);

            // Act & Assert
            Assert.Throws<ArgumentException>(
                () => _detector.getOverlappings(input));
        }

        /// <summary>
        /// Checks that input with exactly 100 characters is accepted.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldAcceptInputWith100Characters()
        {
            // Arrange
            string input = new string('a', 100);

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal(100, result.NewString.Length);
        }

        /// <summary>
        /// Checks that the application returns the expected result for the given example.
        /// </summary>
        [Fact]
        public void GetOverlappings_ShouldReturnExpectedResultForExample()
        {
            // Arrange
            string input = "Mary had a little lamb\n" +
                           "Little lamb, little lamb\n" +
                           "Mary had a little lamb\n" +
                           "It's fleece was white as snow";

            string expected = "Mary had Fizz little Buzz\n" +
                              "Fizz lamb, little Fizz\n" +
                              "Buzz had Fizz little lamb\n" +
                              "FizzBuzz fleece was Fizz as Buzz";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.Equal(expected, result.NewString);
            Assert.Equal(5, result.FizzCount);
            Assert.Equal(3, result.BuzzCount);
            Assert.Equal(1, result.FizzBuzzCount);
        }
    }
}
