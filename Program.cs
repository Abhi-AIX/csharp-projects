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
