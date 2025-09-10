using System;

public class Conditional_Statements
{
    public static void Main()
    {
        Console.WriteLine("===== Conditional Statements in C# =====\n");

        // 1. if statement
        int age = 20;
        Console.WriteLine("1. if Statement:");
        if (age >= 18)
        {
            Console.WriteLine("You are eligible to vote.");
        }
        Console.WriteLine();


        // 2. if-else statement
        int number = 7;
        Console.WriteLine("2. if-else Statement:");
        if (number % 2 == 0)
        {
            Console.WriteLine(number + " is Even");
        }
        else
        {
            Console.WriteLine(number + " is Odd");
        }
        Console.WriteLine();


        // 3. if-else-if ladder
        int marks = 85;
        Console.WriteLine("3. if-else-if Ladder:");
        if (marks >= 90)
        {
            Console.WriteLine("Grade A");
        }
        else if (marks >= 75)
        {
            Console.WriteLine("Grade B");
        }
        else if (marks >= 50)
        {
            Console.WriteLine("Grade C");
        }
        else
        {
            Console.WriteLine("Fail");
        }
        Console.WriteLine();


        // 4. Nested if statement
        bool hasVoterID = true;
        Console.WriteLine("4. Nested if Statement:");
        if (age >= 18)
        {
            if (hasVoterID)
            {
                Console.WriteLine("You can vote.");
            }
            else
            {
                Console.WriteLine("You need a Voter ID.");
            }
        }
        else
        {
            Console.WriteLine("You are under 18.");
        }
        Console.WriteLine();


        // 5. switch statement
        int day = 3;
        Console.WriteLine("5. switch Statement:");
        switch (day)
        {
            case 1:
                Console.WriteLine("Monday");
                break;
            case 2:
                Console.WriteLine("Tuesday");
                break;
            case 3:
                Console.WriteLine("Wednesday");
                break;
            default:
                Console.WriteLine("Invalid day");
                break;
        }
        Console.WriteLine();


        // 6. Ternary operator
        Console.WriteLine("6. Ternary Operator:");
        string result = (age >= 18) ? "Adult" : "Minor";
        Console.WriteLine("You are: " + result);

        Console.WriteLine("\n===== End of Demo =====");
    }
}


//https://chatgpt.com/share/68c0d3b8-5da8-800d-ac32-0acdf382c64c