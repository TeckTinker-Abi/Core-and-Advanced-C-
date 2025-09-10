

using System;

public class Prints
{
    public static void Main(String[] args)
    {
        Console.WriteLine("Hello World");
        Console.WriteLine(100);

        //        2.Console.Write()

        //        Prints text or value without moving to next line.
        //        Rule: Next print will continue on the same line.

        Console.Write("Hello");
        Console.Write("World");

        //🗣 Thanglish: "Write use panna same line la print aagum, newline kudukaadhu."

        //       3.Escape Sequences

        //      Special characters using \.

        Console.WriteLine("Hello\tWorld");   // Tab
        Console.WriteLine("Hello\nWorld");   // New line
        Console.WriteLine("He said: \"C#\""); // Double quotes

        //🗣 Thanglish: "Escape sequence use panna format control panna mudiyum (newline, tab, etc)."

        //        4.String Concatenation

        //Using + to join text and variables.

        string name = "Abi";
        int age = 21;
        Console.WriteLine("Name: " + name + ", Age: " + age);
        //🗣 Thanglish: "Plus sign use panni string oda variables join panna mudiyum."


        //       5.String Formatting({ 0})

        //Older formatting style.

        
        Console.WriteLine("Name: {0}, Age: {1}", name, age);

        //🗣 Thanglish: "Curly braces la index kuduthu format panna mudiyum."

        //        6.String Interpolation($"")

        //Modern & clean way(C# 6.0+).

      
        Console.WriteLine($"Name: {name}, Age: {age}");

        //🗣 Thanglish: "$ sign use panna direct variable name inside curly braces use panna mudiyum."

        //        7.Verbatim String(@"")

        //For multiline or avoid escape sequences.

        Console.WriteLine(@"C:\Users\Abi\Documents\file.txt");
        Console.WriteLine(@"This is 
        a multiline 
        string.");

        //🗣 Thanglish: "At symbol use panna escape sequence ignore aagum, multiline easy ah print panna mudiyum."

        //          8.Formatted Numbers

        //ToString formatting

        //Rule: You can format numbers like currency, percentage, etc.

        double price = 1234.56;
        Console.WriteLine(price.ToString("C"));  // Currency
        Console.WriteLine(price.ToString("F2")); // 2 decimals

        // 🗣 Thanglish: "Number format panna ToString format specifiers use panna mudiyum."

//        9.Using Environment.NewLine

           // Manual newline insertion.

        Console.Write("Line1" + Environment.NewLine + "Line2");
    }
}

