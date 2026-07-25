using System;
using System.Collections.Generic;
using System.Text;

namespace FizzBuzz.Codes
{
    /// <summary>
    /// Specifies the status and error codes for the FizzBuzz operation results.
    /// </summary>
    public enum Codes
    {
        /// <summary>
        /// Indicates that the provided input string is null.
        /// </summary>
        STRING_NULL,

        /// <summary>
        /// Indicates that the input string length falls outside the allowed range of 7 to 100 characters.
        /// </summary>
        LENGTH_OUT_OF_RANGE,

        /// <summary>
        /// Indicates that the string was successfully processed and overlapped according to the FizzBuzz rules.
        /// </summary>
        SUCCESSFULLY_OVERLABED,
    }
}