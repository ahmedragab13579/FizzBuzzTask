using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FizzBuzz.Models
{
    /// <summary>
    /// A generic wrapper class used to encapsulate the result of an operation, 
    /// providing a standardized way to handle success, failure, data payload, and status codes.
    /// </summary>
    /// <typeparam name="T">The type of the data returned in case of a successful operation.</typeparam>
    public class Result<T>
    {
        /// <summary>
        /// Gets a value indicating whether the operation was successful.
        /// </summary>
        public bool IsSuccess { get; }

        /// <summary>
        /// Gets the data payload returned by the operation, if successful.
        /// </summary>
        public T Data { get; }

        /// <summary>
        /// Gets the specific status code associated with the result.
        /// </summary>
        public Codes.Codes Code { get; }

        /// <summary>
        /// Gets an optional descriptive message providing more details about the result or error.
        /// </summary>
        public string? Message { get; }

        private Result(bool isSuccess, T data, Codes.Codes error, string? message = null)
        {
            IsSuccess = isSuccess;
            Data = data;
            Code = error;
            Message = message;
        }

        /// <summary>
        /// Creates a successful result containing the specified data and success code.
        /// </summary>
        /// <param name="data">The data to return.</param>
        /// <param name="code">The success status code.</param>
        /// <returns>A successful <see cref="Result{T}"/> instance.</returns>
        public static Result<T> Success(T data, Codes.Codes code) => new Result<T>(true, data, code);

        /// <summary>
        /// Creates a failure result containing the specified error code and descriptive message.
        /// </summary>
        /// <param name="code">The error status code.</param>
        /// <param name="message">The descriptive error message.</param>
        /// <returns>A failed <see cref="Result{T}"/> instance.</returns>
        public static Result<T> Failure(Codes.Codes code, string message) => new Result<T>(false, default, code, message);
    }
}