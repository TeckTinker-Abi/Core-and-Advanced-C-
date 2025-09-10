                                            //Variables in C#

//A Variable is a named storage in memory that holds data which can be used and changed while the program runs.

//👉 Simply: Variable is like a container(dabba) that stores data.

//Naming Rules:

        //Variable names must start with a letter or underscore _.
        //❌ Cannot start with number or special characters.

        //Cannot use C# keywords (like int, class, for) as variable names.

        //Should be meaningful. Example: age, studentName, not x1, abc.

        //Case-sensitive → Age and age are different.

        //Use camelCase convention for local variables (e.g., studentName).

//Scope Rules:

        //Variable can only be used inside the block where it is declared.
        //Example: a variable declared inside a method cannot be used outside it.

//Initialization:

        //If you don’t assign a value → local variables (inside methods) must be initialized before use.

        //Class-level variables get default values automatically.

// 👉 Simple ah sollanum na: Variable = Dabba, Rules follow panni name kudukkanum, different dabba types irukkum.

using System;

class Variable
{
    public static void Main(string[] args)
    {
        // datatype variable_name = value;

        int age = 10 ;
        Console.WriteLine(age);
    }
}

// http/s://chatgpt.com/share/68c051a2-1a3c-800d-af82-b86e6a1690ae