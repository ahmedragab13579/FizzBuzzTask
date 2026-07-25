namespace FizzBuzz.Models
{
    /// <summary>
    /// Represents the final output of the FizzBuzz detection algorithm.
    /// </summary>
    public class FizzBuzzResult
    {
        /// <summary>
        /// Gets or sets the processed string with Fizz, Buzz, and FizzBuzz replacements.
        /// </summary>
        public string OutputString { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the total number of Fizz, Buzz, and FizzBuzz replacements made in the string.
        /// </summary>
        public int Count { get; set; }
    }
}