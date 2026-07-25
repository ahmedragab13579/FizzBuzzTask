using FizzBuzz.Enums;
using FizzBuzz.Messages;
using FizzBuzz.Models;
using System.Text;

namespace FizzBuzz.Services
{
    /// <summary>
    /// Provides the core algorithm to detect and replace words in a string based on FizzBuzz rules.
    /// </summary>
    public class FizzBuzzDetector
    {
        /// <summary>
        /// Processes the input string, replacing every third alphanumeric word with "Fizz", 
        /// every fifth with "Buzz", and words that are multiples of both with "FizzBuzz".
        /// Non-alphanumeric characters and whitespaces are skipped from word counting but retained in the output.
        /// </summary>
        /// <param name="s">The input string to be evaluated. Must not be null and should be between 7 and 100 characters in length.</param>
        /// <returns>
        /// A <see cref="Result{FizzBuzzResult}"/> containing the modified string and the total number of replacements made if successful, 
        /// or a failure result containing the appropriate error code and message if validation fails.
        /// </returns>
        public Result<FizzBuzzResult> getOverlappings(string s)
        {
            if (s == null)
                return Result<FizzBuzzResult>.Failure(Codes.Codes.STRING_NULL, FizzBuzzMessages.StringCanNotBeNull);

            if (s.Length < 7 || s.Length > 100)
                return Result<FizzBuzzResult>.Failure(Codes.Codes.LENGTH_OUT_OF_RANGE, FizzBuzzMessages.LengthMustBeBetween7And100);

            var outputBuilder = new StringBuilder();
            int wordCount = 0;
            int matchCount = 0;
            int i = 0;

            while (i < s.Length)
            {
                if (!char.IsLetterOrDigit(s[i]))
                {
                    outputBuilder.Append(s[i]);
                    i++;
                    continue;
                }

                int wordStart = i;
                while (i < s.Length && char.IsLetterOrDigit(s[i]))
                {
                    i++;
                }

                string currentWord = s.Substring(wordStart, i - wordStart);
                wordCount++;

                bool isFizz = wordCount % 3 == 0;
                bool isBuzz = wordCount % 5 == 0;

                if (isFizz && isBuzz)
                {
                    outputBuilder.Append(FizzBuzzEnum.FizzBuzz.ToString());
                    matchCount++;
                }
                else if (isFizz)
                {
                    outputBuilder.Append(FizzBuzzEnum.Fizz.ToString());
                    matchCount++;
                }
                else if (isBuzz)
                {
                    outputBuilder.Append(FizzBuzzEnum.Buzz.ToString());
                    matchCount++;
                }
                else
                {
                    outputBuilder.Append(currentWord);
                }
            }

            var finalResult = new FizzBuzzResult
            {
                OutputString = outputBuilder.ToString(),
                Count = matchCount
            };

            return Result<FizzBuzzResult>.Success(finalResult, Codes.Codes.SUCCESSFULLY_OVERLABED);
        }
    }
}