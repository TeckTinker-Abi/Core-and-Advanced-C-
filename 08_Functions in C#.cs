                                                //Functions in C#

//👉 A function (also called a method in C#) is a block of code that performs a specific task, can be reused, and helps in organizing code.

//✅ Rules of Functions in C#

        //Function must be declared inside a class or struct.

        //Function name should follow identifiers rules (letters, digits, underscore, but cannot start with a digit).

        //Functions can return a value (return type) or be void if nothing is returned.

        //Parameters must have a data type.

        //You can use default parameters, named parameters, optional parameters.

        //return statement is required if the function has a return type other than void.

        //Functions can be static (called without object) or non-static (need object).

//🗣️ Thanglish Line:
        //👉 "Function-na oru task-ai reusable-a panna oru code block-nu nenachu konga."
        //(Meaning: Think of a function as a reusable code block to perform a task.)

//🛠️ Types of Functions in C#

        //Built-in Functions → Provided by .NET (e.g., Console.WriteLine(), Math.Sqrt()).

        //User-defined Functions → Written by the programmer.

        //Static Functions → Declared with static, can be called without creating an object.

        //Instance Functions → Need object creation to call.

        //Parameterless Functions → No parameters.

        //Parameterized Functions → Accept parameters.

        //Function with Return Value → Returns result.

        //Void Function → No return.

        //Recursive Function → Calls itself.

        //Overloaded Functions → Same name but different parameter lists.

//📄 Syntax of a Function
    
        //<AccessModifier> <ReturnType> <FunctionName>(parameters)
        //{
        //    // Function body
        //    return value; // (if return type is not void)
        //}


using System;


class functions
{
    
        // 1. Function with no return (void) and no parameter
    public void SayHello()
    {
        Console.WriteLine("Hello World!");
    }

    public void SayHello(String name)
    {
        Console.WriteLine($"Name : {name} ");
    }

    // 2. Function with parameters and return value
    public int Add(int a, int b)
    {
        return a + b;
    }

    // 3. Static Function
    public static void StaticFunc()
    {
        Console.WriteLine("This is a static function.");
    }

    // 4. Function with default parameter
    public void Greet(string name = "Friend")
    {
        Console.WriteLine("Hello, " + name);
    }

    // 5. Recursive Function
    public int Factorial(int n)
    {
        if (n == 0) return 1;
        return n * Factorial(n - 1);
    }

    // 6. Overloaded Functions
    public void Show(int a)
    {
        Console.WriteLine("Integer: " + a);
    }

    public void Show(string s)
    {
        Console.WriteLine("String: " + s);
    }

    // Main method
    static void Main()
    {
        functions obj = new functions();

        obj.SayHello();                       // void function
        obj.SayHello("Abishek");
        Console.WriteLine(obj.Add(5, 10));    // function with return
        StaticFunc();                         // static function
        obj.Greet();                          // default parameter
        obj.Greet("Abishek");                 // parameterized
        Console.WriteLine(obj.Factorial(5));  // recursion
        obj.Show(100);                        // overload int
        obj.Show("Hello C#");                 // overload string
    }
}

//https://chatgpt.com/share/68c0db25-39ac-800d-bfe0-54ce8e92660a