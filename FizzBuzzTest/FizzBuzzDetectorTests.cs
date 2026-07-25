using FizzBuzz.Codes;
using FizzBuzz.Enums;
using FizzBuzz.Messages;
using FizzBuzz.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace FizzBuzzTest
{
    /// <summary>
    /// Contains unit tests for the <see cref="FizzBuzzDetector"/> class to ensure algorithmic correctness and proper input validation.
    /// </summary>
    public class FizzBuzzDetectorTests
    {
        private readonly FizzBuzzDetector _detector;

        /// <summary>
        /// Initializes a new instance of the <see cref="FizzBuzzDetectorTests"/> class and sets up the System Under Test (SUT).
        /// </summary>
        public FizzBuzzDetectorTests()
        {
            _detector = new FizzBuzzDetector();
        }

        /// <summary>
        /// Verifies that a valid input string processes correctly, replacing multiples of 3 and 5 with Fizz, Buzz, or FizzBuzz, and returns the expected replacement count.
        /// </summary>
        [Fact]
        public void GetOverlappings_ValidInput_ReturnsSuccessResultWithExpectedCountAndString()
        {
            // Arrange
            string input = "Mary had a little lamb\nLittle lamb, little lamb\nMary had a little lamb\nIts fleece was white as snow";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(9, result.Data.Count);
            Assert.Contains(FizzBuzzEnum.Fizz.ToString(), result.Data.OutputString);
            Assert.Contains(FizzBuzzEnum.Buzz.ToString(), result.Data.OutputString);
            Assert.Contains(FizzBuzzEnum.FizzBuzz.ToString(), result.Data.OutputString);
        }

        /// <summary>
        /// Verifies that providing a null input string results in a failure with the appropriate STRING_NULL error code.
        /// </summary>
        [Fact]
        public void GetOverlappings_NullInput_ReturnsFailureWithNullError()
        {
            // Arrange
            string input = null;

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(Codes.STRING_NULL, result.Code);
        }

        /// <summary>
        /// Verifies that providing an input string shorter than the minimum allowed length (7) results in a failure with the LENGTH_OUT_OF_RANGE error code.
        /// </summary>
        [Fact]
        public void GetOverlappings_LengthLessThanSeven_ReturnsFailureWithLengthError()
        {
            // Arrange
            string input = "Short";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(Codes.LENGTH_OUT_OF_RANGE, result.Code);
        }

        /// <summary>
        /// Verifies that providing an input string longer than the maximum allowed length (100) results in a failure with the LENGTH_OUT_OF_RANGE error code.
        /// </summary>
        [Fact]
        public void GetOverlappings_LengthMoreThanOneHundred_ReturnsFailureWithLengthError()
        {
            // Arrange
            string input = new string('A', 105);

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(Codes.LENGTH_OUT_OF_RANGE, result.Code);
        }

        /// <summary>
        /// Verifies that a valid input string without enough words to trigger Fizz or Buzz returns a success result with a zero replacement count.
        /// </summary>
        [Fact]
        public void GetOverlappings_NoMultiplesOfThreeOrFive_ReturnsSuccessWithZeroCount()
        {
            // Arrange
            string input = "Hello world";

            // Act
            var result = _detector.getOverlappings(input);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(0, result.Data.Count);
            Assert.Equal(Codes.SUCCESSFULLY_OVERLABED, result.Code);
        }
    }
}