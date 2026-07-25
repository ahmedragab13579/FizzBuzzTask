using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzz.Enums
{
    /// <summary>
    /// Specifies the replacement words used in the FizzBuzz algorithmic detection.
    /// </summary>
    public enum FizzBuzzEnum
    {
        /// <summary>
        /// Represents the replacement word for every 5th alphanumeric word.
        /// </summary>
        Buzz,

        /// <summary>
        /// Represents the replacement word for every 3rd alphanumeric word.
        /// </summary>
        Fizz,

        /// <summary>
        /// Represents the replacement word for alphanumeric words that are multiples of both 3 and 5.
        /// </summary>
        FizzBuzz
    }
}