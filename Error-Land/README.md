# ErrorLand - C# Exception Simulator

**ErrorLand** is a beginner-friendly C# console application designed to help developers understand, trigger, and handle various types of exceptions in a safe and controlled environment.

---

## What Is This?

ErrorLand intentionally simulates common and uncommon exceptions in C# so you can:

- Learn how exceptions work
- Practice using `try-catch-finally`
- Understand how the .NET runtime throws, catches, and traces exceptions
- Visualize and log properties like `Message`, `StackTrace`, `TargetSite`, and more

---

## What You’ll Learn

- How to trigger exceptions like `NullReferenceException`, `FormatException`, `FileNotFoundException`, etc.
- How to use exception object properties for debugging
- How to write `catch` blocks for specific exception types
- How to use `checked` for numeric overflow detection
- How to throw and re-throw custom exceptions
- Real-world exception handling patterns

---

## Simulated Exceptions in ErrorLand

| Exception Type              | Scenario Description                            |
|----------------------------|--------------------------------------------------|
| FormatException            | Parsing `"abc"` as an `int`                     |
| DivideByZeroException      | Dividing a number by `0`                        |
| FileNotFoundException      | Reading a missing file                          |
| IndexOutOfRangeException   | Accessing out-of-bound array index              |
| ArgumentNullException      | Passing null to a method expecting input        |
| InvalidOperationException  | Modifying a list during iteration               |
| OverflowException          | Using `checked` on an arithmetic overflow       |
| NullReferenceException     | Calling methods on a `null` object              |
| InvalidCastException       | Casting incompatible types (e.g., string → int) |
| ArrayTypeMismatchException | Adding wrong type into an array                 |
| TimeoutException           | Simulated long operation timeout                |
| KeyNotFoundException       | Accessing missing key in a dictionary           |
| UnauthorizedAccessException| Accessing a file without permission             |
| NotSupportedException      | Trying unsupported functionality                |
| StackOverflowException     | Infinite recursion (theory only)               |
| OutOfMemoryException       | Simulated memory exhaustion (conceptual only)   |
| Custom Exception           | Triggered when user types "bug" input           |

---

## Features

- Modular method design (one method per exception)
- Informative `Console.WriteLine()` output
- Displays detailed `Exception` object properties:
  - `Message`
  - `StackTrace`
  - `TargetSite`
  - `InnerException`
  - `Source`
- Interactive menu-driven interface
- Easy to expand and customize

---

## Why Build This?

Because debugging is not just about fixing errors — it's about understanding them. ErrorLand gives you a risk-free sandbox to explore the exceptions C# developers deal with in the real world.

---

## How to Run

1. Clone or download the repo
2. Open the solution in Visual Studio / VS Code
3. Build the project
4. Run it in the terminal or debugger
5. Play around with different options!

---

Medium: [@aibhi.dev]
(https://medium.com/@aibhi.dev/c-exceptions-my-journey-building-errorland-28d024cea4a6)  

