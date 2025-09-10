//									Data Types in C#

    //In C#, data types define what kind of data a variable can hold.
    //Every variable must have a data type (either value type or reference type).

    //🔹 1. Categories of Data Types
    //		A. Value Types

    //		Stored directly in memory (stack).

    //		Contains actual data.

    //		Examples: int, float, char, bool, struct, enum.

    //		👉 Thanglish: "Value types na actual data ah direct memory la store aagum."

    //B.Reference Types

    //		Stored in heap memory, and variable holds the reference (address).

    //		Examples: string, object, arrays, class, interface, delegate.

    //		👉 Thanglish: "Reference types la variable data oda address ah store pannum."

    //C.Pointer Types

    //		Used in unsafe code blocks.

    //		Stores memory address of another type.

    //		Rarely used in modern applications.

    //		👉 Thanglish: "Pointer types unsafe code la mattum use pannuvanga, adhula memory address store aagum."


    //2.Built -in Data Types
    
    //| Data Type      | Size     | Range / Values                  | Example              |
    //| ------------   |--------- | ------------------------------- | -------------------- |
    //| **byte * *     | 8 - bit  | 0 to 255                        | byte a = 100;        |
    //| **sbyte * *    | 8 - bit  | -128 to 127                     | sbyte b = -50;       |
    //| **short * *    | 16 - bit | -32,768 to 32,767               | short c = 20000;     |
    //| **ushort * *   | 16 - bit | 0 to 65,535                     | ushort d = 60000;    |
    //| **int * *      | 32 - bit | -2,147,483,648 to 2,147,483,647 | int e = 1000;        |
    //| **uint * *     | 32 - bit | 0 to 4,294,967,295              | uint f = 5000;       |
    //| **long * *     | 64 - bit | -9 quintillion to 9 quintillion | long g = 999999;     |
    //| **ulong * *    | 64 - bit | 0 to 18 quintillion             | ulong h = 100000;    |
    //| **float * *    | 32 - bit | \~7 digits precision            | float i = 3.14f;     |
    //| **double * *   | 64 - bit | \~15 - 16 digits precision      | double j = 3.14159;  |
    //| **decimal * *  | 128 - bit | 28 - 29 digits precision       | decimal k = 100.50m; |
    //| **char * *     | 16 - bit | Unicode characters              | char l = 'A'; |
    //| **bool * *     | 1 - bit(logical) | true / false            | bool m = true;    |
    //| **string * *   | varies | sequence of chars                 | string name = "Abi"; |
    //| **object * *   | base type of all | any type                | object o = 123;      |
    //| **dynamic * *  | runtime binding | any type at runtime      | dynamic d = "Hello"; |
    //| **var * *      | compiler decides | inferred type           | var x = 10;          |
    //| **nullable * * | add `?`          | supports null           | int? y = null;       |


//👉 Thanglish: "Idhu ellam C# la default ah irukkura datatypes. Size and range ellam fixed ah irukkum."



using System;

public class Dara_Types
{
	public static void Main(string[] args)
	{
        // ---------- VALUE TYPES ----------

        // byte (0 to 255)
        byte a = 200;
        Console.WriteLine("byte: " + a); // Output: 200
        // Thanglish: "Byte la positive small numbers mattum store pannalam."

        // sbyte (-128 to 127)
        sbyte b = -100;
        Console.WriteLine("sbyte: " + b); // Output: -100
        // Thanglish: "sbyte la negative + positive small numbers store aagum."

        // short (-32,768 to 32,767)
        short c = 30000;
        Console.WriteLine("short: " + c); // Output: 30000
        // Thanglish: "short medium size numbers ku use aagum."

        // ushort (0 to 65,535)
        ushort d = 60000;
        Console.WriteLine("ushort: " + d); // Output: 60000
        // Thanglish: "ushort la negative kudukka mudiyadhu."

        // int (-2B to 2B)
        int e = 100000;
        Console.WriteLine("int: " + e); // Output: 100000
        // Thanglish: "int normal ah most use pannuvanga."

        // uint (0 to 4B)
        uint f = 4000000000;
        Console.WriteLine("uint: " + f);
        // Thanglish: "uint la only positive values mattum."

        // long (-9Q to 9Q)
        long g = 9999999999;
        Console.WriteLine("long: " + g);
        // Thanglish: "long la periya numbers store panna use pannuvanga."

        // ulong (0 to 18Q)
        ulong h = 10000000000;
        Console.WriteLine("ulong: " + h);
        // Thanglish: "ulong la positive periya numbers."

        // float (~7 precision, 'f' required)
        float i = 3.14f;
        Console.WriteLine("float: " + i);
        // Thanglish: "float la decimal numbers with small precision."

        // double (~15 precision)
        double j = 3.14159265359;
        Console.WriteLine("double: " + j);
        // Thanglish: "double float ah vida nalla precision kudukkum."

        // decimal (28-29 precision, 'm' required)
        decimal k = 100.1234567890123456789012345m;
        Console.WriteLine("decimal: " + k);
        // Thanglish: "decimal la money calculations ku use pannuvanga."

        // char (Unicode character)
        char l = 'A';
        Console.WriteLine("char: " + l);
        // Thanglish: "char la single letter ah store pannalam."

        // bool (true/false)
        bool m = true;
        Console.WriteLine("bool: " + m);
        // Thanglish: "bool la true/false mattum store aagum."


        //-----REFERENCE DATATYPES---

        string name = "Abishek";
        Console.WriteLine("Name : " + m);
        // Thanglish: "string la words/sentences store aagum."

        object o = 123; //abjfb
        Console.WriteLine("Object" + o);
        // Thanglish: "object ellathukum base, number um text um store pannalam."

        dynamic dyna = "Dynamic Datatype";
        Console.WriteLine("Dyanamic before : " + dyna);
        dyna = 1243;
        Console.WriteLine("Dynamic After  : " + dyna);
        // Thanglish: "dynamic la type runtime la decide aagum."

        // var (compiler decides type at compile time)
        var x = 10; // int
        Console.WriteLine("var: " + x);
        // Thanglish: "var la compiler auto ah type detect pannum."

        // ---------- NULLABLE ----------
        int? nullableInt = null;
        Console.WriteLine("nullable int: " + nullableInt);
        // Thanglish: "normal int ku null kudukka mudiyadhu, nullable use panna kudukkalaam."

        // ---------- POINTER (Unsafe) ----------
        // Note: Requires 'unsafe' context + /unsafe compile option.
        // unsafe
        // {
        //     int num = 10;
        //     int* p = &num;
        //     Console.WriteLine("Pointer: " + *p);
        // }
        // Thanglish: "Pointers unsafe code la mattum use pannuvanga."


    }
}


//3.Rules for Data Types in C#

//Variable Declaration Rule

//Must declare type before using.
//👉 int a = 10;

//👉 Thanglish: "Variable use panna munadi type declare panna vendiyadhu."

//Type Safety Rule

//C# is strongly typed → mismatched types not allowed.
//👉 int x = "Hello"; ❌

//👉 Thanglish: "Type mismatch na compiler error kudukkum."

//Default Values Rule

//If not initialized, value types get default value (0, false, null).
//👉 int x = 0; bool y = false;

//👉 Thanglish: "Initialize panna illati default value set aagum."

//Nullable Rule

//Normal value types cannot be null, unless specified as nullable.
//👉 int? a = null;

//👉 Thanglish: "Normal int la null kudukka mudiyadhu, nullable use pannina kudukkalaam."

//Type Conversion Rule

//Implicit Conversion (small → big type automatically).
//👉 int x = 10; double y = x;

//Explicit Conversion(big → small needs cast).
//👉 double d = 9.8; int i = (int)d;

//👉 Thanglish: "Small type la irundhu big type ku automatic ah pogum, reverse panna casting thevai."

//Var vs Dynamic Rule

//var: type decided at compile-time.

//dynamic: type decided at runtime.

//👉 Thanglish: "Var compile time la type fix pannum, dynamic runtime la type decide pannum."