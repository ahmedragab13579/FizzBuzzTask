# FizzBuzzTask

A C# .NET class library that provides a unique implementation of the FizzBuzz algorithm applied to strings rather than sequences of numbers.

## Project Description

Instead of iterating through numbers, this `FizzBuzzTask` evaluates words within a given string. It processes the input string and replaces specific words based on their position (word count), adhering to FizzBuzz rules.

### Core Logic (`FizzBuzzDetector`)

The primary service is the `FizzBuzzDetector` which exposes the method `getOverlappings(string s)`. It behaves as follows:

- It iterates through the string, identifying "words" as consecutive alphanumeric characters.
- Non-alphanumeric characters (including whitespaces and punctuation) are skipped from the word count but retained exactly as they are in the final output.
- **Fizz Replacement:** Every 3rd word is replaced by the word `Fizz`.
- **Buzz Replacement:** Every 5th word is replaced by the word `Buzz`.
- **FizzBuzz Replacement:** Every word that is both a multiple of 3 and 5 (i.e., 15th, 30th, etc.) is replaced by `FizzBuzz`.
- **Default:** All other words are kept in their original form.

### Validation Rules

The input string `s` is subject to the following validations:

1. **Null Check:** Cannot be `null`. Returns error code `STRING_NULL`.
2. **Length Check:** Must be between 7 and 100 characters in length. Returns error code `LENGTH_OUT_OF_RANGE`.

### Return Type (`Result<FizzBuzzResult>`)

The method returns a strongly typed wrapper `Result<FizzBuzzResult>` which encapsulates:

- Success/Failure status.
- A custom Result Code (`Codes.cs`) and Message (`FizzBuzzMessages.cs`).
- The payload `FizzBuzzResult` containing:
  - `OutputString`: The transformed string.
  - `Count`: The total number of Fizz/Buzz/FizzBuzz replacements made.

## Architecture & Structure

The solution contains two projects:

### 1. FizzBuzz (Main Project)

- **Services:** Contains `FizzBuzzDetector.cs` housing the core business logic.
- **Models:** Contains `Result.cs` (generic response wrapper) and `FizzBuzzResult.cs` (payload for successful evaluations).
- **Enums:** Contains `FizzBuzzEnum.cs` defining `Fizz`, `Buzz`, and `FizzBuzz`.
- **Codes:** Contains integer/string constants representing success and error codes.
- **Messages:** Contains predefined message constants for validation errors.

### 2. FizzBuzzTest

- A unit test project verifying the behavior of the `FizzBuzzDetector`, ensuring correct string replacements and validation edge cases.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (latest version recommended)

## Getting Started

### Build the Project

To build the solution, navigate to the root directory (`Solution1`) and run:

```bash
dotnet build
```

### Run Tests

To execute the unit tests and verify the string manipulation logic, run the following command in the root directory:

```bash
dotnet test
```
