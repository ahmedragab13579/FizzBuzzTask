namespace FizzBuzz.Messages
{
    /// <summary>
    /// Provides centralized constant string messages used for validation and error reporting across the application.
    /// </summary>
    public static class FizzBuzzMessages
    {
        /// <summary>
        /// Error message indicating that the provided input string is null.
        /// </summary>
        public const string StringCanNotBeNull = "Input string cannot be null.";

        /// <summary>
        /// Error message indicating that the input string length does not meet the specified constraints (between 7 and 100 characters).
        /// </summary>
        public const string LengthMustBeBetween7And100 = "Length of the input string must be between 7 and 100 characters.";
    }
}