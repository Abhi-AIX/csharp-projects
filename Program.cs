using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

bool isExit = false;

while (!isExit)
{
    Console.WriteLine();
    ShowMenu();
    string readLine = Console.ReadLine().Trim().ToLower();
    int option = 0;

    bool isValid = !string.IsNullOrEmpty(readLine) && int.TryParse(readLine, out option);

    if (!isValid)
    {
        Console.Write("Choose a valid option:");
        continue;
    }

    switch (option)
    {
        case 1:
            SimulateFileReadError();
            break;

        case 2:
            SimulateDivision();
            break;

        case 3:
            SimulateInputParsing();
            break;

        case 4:
            SimulateRandomCrash();
            break;

        case 5:
            IndexOutOfRangeExceptionMethod();
            break;

        case 6:
            NullReferenceExceptionMethod();
            break;

        case 7:
            ArgumentNullExceptionMethod();
            break;

        case 8:
            InvalidOperationExceptionMethod();
            break;

        case 9:
            InvalidCastSimulator();
            break;

        case 10:
            ArrayTypeMismatchSimulator();
            break;

        case 11:
            SimulateOverflowWithChecked();
            break;

        case 12:
            isExit = true;
            break;

    }
}

void ShowMenu()
{
    Console.WriteLine("Welcome to the Bug Simulator5");
    Console.WriteLine("1. Simulate File Read Error");
    Console.WriteLine("2. Simulate Division");
    Console.WriteLine("3. Simulate Input Parsing");
    Console.WriteLine("4. Simulate Random Crash (Custom Exception)");
    Console.WriteLine("5. Simulate Index Out of Range");
    Console.WriteLine("6. Simulate Null Reference");
    Console.WriteLine("7. Simulate Argument Null");
    Console.WriteLine("8. Simulate Invalid Operation");
    Console.WriteLine("9. Simulate Invalid Cast");
    Console.WriteLine("10. Simulate Array Type Mismatch");
    Console.WriteLine("11. Simulate Overflow With Checked");
    Console.WriteLine("12. Exit");


    Console.WriteLine("9. Exit");
}

void SimulateFileReadError()
{
    StreamReader sr = null;

    try
    {
        sr = new StreamReader("/dotnetworkspace/ErrorLand");
        string line = sr.ReadToEnd();
        line = Console.ReadLine();


    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"message: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
    finally
    {
        sr.Close();
    }

}

void SimulateDivision()
{

    int a = 0;
    int b = 0;
    int result = 0;

    try
    {

        Console.Write("Enter the numerator (a): ");
        string readLineInt = Console.ReadLine().Trim().ToLower();
        a = int.Parse(readLineInt);

        Console.Write("Enter the denominator (b): ");
        string readLineIntb = Console.ReadLine().Trim().ToLower();
        b = int.Parse(readLineIntb);

        result = a / b;

    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Invalid number format. Please enter numeric values.\nmessage: {ex.Message}");
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"You tried to divide by zero. That’s not allowed!\nmessage: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }

    Console.WriteLine($"Result: {result}");

}


void SimulateInputParsing()
{

    int input = 0;

    try
    {
        Console.Write("Enter your fav number:");

        string readLineInt = Console.ReadLine().Trim().ToLower();
        input = int.Parse(readLineInt);

    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Invalid number format. Please enter numeric values.\nmessage: {ex.Message}");
    }
    catch (OverflowException ex)
    {
        Console.WriteLine($"That number is too large or too small.\nmessage: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}

void SimulateRandomCrash()
{

    /*
    User Input --> if (input == "bug") --> throw BugDetectedException
         |
        try {
             // user enters "bug"
         }
        catch (BugDetectedException)
             --> "⚠ A wild bug appeared!"
        catch (Exception)
             --> generic error

    */


    Console.Write("Enter any input: ");
    string input = Console.ReadLine().Trim().ToLower();

    try
    {
        if (input == "bug")
        {
            throw new BugDetectedException("A wild bug appeared! Simulation crashed intentionally.");
        }
        Console.WriteLine("No crash occured!");
    }
    catch (BugDetectedException ex)
    {
        Console.WriteLine($"Custom Exception Triggered: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }

}


void IndexOutOfRangeExceptionMethod()
{
    int[] arr = new int[5];

    try
    {
        Console.WriteLine($"{arr[7]}");
    }
    catch (IndexOutOfRangeException ex)
    {
        Console.WriteLine($"{ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}

void NullReferenceExceptionMethod()
{
    string s = null;

    try
    {
        Console.WriteLine(s.Length);
    }
    catch (NullReferenceException ex)
    {
        Console.WriteLine($"{ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}


string print(string message)
{
    if (message == null)
        throw new ArgumentNullException(nameof(message), "Message cannot be null");

    return message;
}

void ArgumentNullExceptionMethod()
{
    try
    {
        print(null);
    }
    catch (NullReferenceException ex)
    {
        Console.WriteLine($"{ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}


void InvalidOperationExceptionMethod()
{
    try
    {
        var list = new List<int> { 1, 2, 3 };

        foreach (var i in list)
        {
            list.Add(4); // Modifying during iteration
        }
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"{ex.Message}");
        Console.WriteLine($"Details: {ex.StackTrace}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}

void InvalidCastSimulator()
{
    try
    {
        object obj = "This is a string";
        int num = (int)obj; // Can't cast string to int
    }
    catch (InvalidCastException ex)
    {
        Console.WriteLine($"Caught InvalidCastException: {ex.Message}");
        Console.WriteLine($"Details: {ex.Message}");
        Console.WriteLine($"Details: {ex.StackTrace}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}

void ArrayTypeMismatchSimulator()
{
    try
    {
        string[] stringArray = new string[3];
        object[] objectArray = stringArray;
        objectArray[0] = 1234; // Adding int into string[]
    }
    catch (ArrayTypeMismatchException ex)
    {
        Console.WriteLine($"Caught ArrayTypeMismatchException: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine("Something unexpected happened.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}


void SimulateOverflowWithChecked()
{
    try
    {
        Console.WriteLine("Simulating overflow with checked block...");
        int value = int.MaxValue;
        int result = checked(value + 1);
    }
    catch (OverflowException ex)
    {
        Console.WriteLine("Overflow caught!");
        Console.WriteLine($"Message: {ex.Message}");
        Console.WriteLine($"StackTrace: {ex.StackTrace}");
        Console.WriteLine($"TargetSite: {ex.TargetSite}");
        Console.WriteLine($"Source: {ex.Source}");

    }
    catch (Exception ex)
    {
        Console.WriteLine("Something else went wrong.");
        Console.WriteLine($"Details: {ex.Message}");
    }
}

/*
FormatException: Trying to parse "abc" as a number	“Why did my app crash when I typed text?”
DivideByZeroException: Doing 100 / 0 when user enters 0 as divisor	“Oops! Unexpected math failure.”
FileNotFoundException: Trying to open a missing file	“The file is missing!”
IndexOutOfRangeException: Accessing arr[10] when array has only 5 items	“Why did my loop break?”
ArgumentNullException: Passing null where a method expected a real object	“My code doesn’t expect this to be empty.”
InvalidOperationException: Performing an illegal action in the current state	“You clicked something at the wrong time.”
OverflowException: Parsing a very large number into int	“This number is too big!”
NullReferenceException: Calling a method on a null object	“You forgot to initialize the object.”

System.Object
   ↳ System.Exception
        ↳ System.SystemException (built-in errors)
            ↳ FormatException
            ↳ DivideByZeroException
            ↳ IndexOutOfRangeException
            ↳ FileNotFoundException
            ↳ ArgumentNullException
        ↳ System.ApplicationException (rarely used now)
        ↳ YourCustomException


Because real-world problems happen all the time:

Scenario	Possible Error
User Input	Typing “abc” when asked for age → FormatException
Calculations	Dividing by 0 → DivideByZeroException
Files	File doesn’t exist → FileNotFoundException
Databases	SQL command fails or DB not found
Network/API	Server not reachable, timeout

Flow ->
1. Code inside try block throws an exception.
2. Runtime searches for the closest catch block.
3. If found, that catch block runs.
4. Before that, any related finally blocks are executed.
5. If no catch block is found, program crashes.

Are compiler-generated exceptions different from runtime exceptions in C#?
Short Answer:
No — all exceptions in C# are runtime exceptions.
The compiler never throws exceptions. It only throws compile-time errors, not exceptions.


Exception Object Methods & Properties (in C#)
When an error (exception) occurs, C# creates an Exception object. This object gives you built-in methods and properties to understand and react to the error.

Key Exception Properties:
Property	Purpose
Message	Shows a human-readable error message. Useful for logging or UI display.
StackTrace	Shows the path of method calls that led to the error (call stack).
Source	Tells which assembly, class, or method caused the error.
TargetSite	The method that threw the exception. Helpful for debugging context.
InnerException	If the current exception was caused by another, it links to the original one.
HResult	A coded number for the exception. Used in COM/Windows error handling.
Data	A dictionary (key-value pairs) to store custom exception metadata.
HelpLink	Optional URL or path to a help file explaining the error.

🔧 Syntax (Accessing Exception Properties)
csharp
Copy
Edit
catch (Exception ex)
{
    Console.WriteLine(ex.Message);        // Error message
    Console.WriteLine(ex.StackTrace);     // Call trace
    Console.WriteLine(ex.Source);         // Origin of exception
    Console.WriteLine(ex.TargetSite);     // Method that threw error
    Console.WriteLine(ex.InnerException); // Root cause, if any
}

checked Keyword – Conceptual Understanding
C# normally ignores overflows in numeric types (like int or byte). This can cause silent bugs.

The checked keyword forces the compiler/runtime to throw an OverflowException when:

A number exceeds its data type limit.

A conversion fails due to overflow.

Syntax of checked
csharp
Copy
Edit
// Checked block
checked
{
    // numeric operations
}

// Inline checked expression
int result = checked(a + b);
Use it for safety in math-heavy or sensitive operations, especially when you're dealing with large numbers, currency, or converting between types like int, byte, long, etc.

When to Throw an Exception?
Use throw to stop execution when something goes wrong — such as invalid input, impossible calculations, or missing resources.
Real-life analogy:
You’re driving, but the engine temperature spikes — you stop the car and raise the issue (throw) instead of continuing and damaging the engine.

throw new ExceptionType("Optional message explaining what went wrong.");

You can also customize the message to guide developers or users better.

Common Built-in Exception Types
Exception Type	    |            When to Use It
ArgumentException:           Wrong argument passed to a method (e.g. negative salary)
ArgumentNullException: 	     Required argument is null
InvalidOperationException: 	 The object is in an invalid state for the operation
FormatException:             Data isn’t in the right format (e.g., parsing “abc” to int)
OverflowException:         	 A number is too big for the data type (e.g., int.Parse("99999999999999"))
DivideByZeroException:     	 Division by zero (e.g., 100 / 0)
IOException:                 File read/write failed
NotSupportedException:     	 An operation isn't supported (e.g., trying to edit a read-only field)

When to Throw Exceptions
When the method cannot continue safely

When an invalid value is passed

When required input is missing

When business rules are violated

Re-throwing an Exception

catch (Exception ex)
{
    // Log or partially handle
    throw; // Preserve original stack trace
}

Use throw; to re-throw an exception exactly as it was, keeping the original error context.


*/