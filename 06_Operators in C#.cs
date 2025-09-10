                                //Operators in C#

//In C#, Operators are special symbols that perform operations on operands (variables and values).

//👉 Syntax Rule:

        //Operand Operator Operand (Example: a + b)

        //Some operators are Unary (work on one operand) and some are Binary (work on two operands).

//1. Arithmetic Operators

            //Used for mathematical calculations.

            //Operator	Meaning	Example
            //+	Addition	a + b
            //-	Subtraction	a - b
            //*	Multiplication	a * b
            ///	Division	a / b
            //%	Modulus (remainder)	a % b

            //⚡ Rule: Division between integers gives integer result, unless one is float/double.

//2. Relational (Comparison) Operators

            //Used to compare two values.

            //Operator	Meaning	Example
            //==	Equal to	a == b
            //!=	Not equal	a != b
            //>	Greater than	a > b
            //<	Less than	a < b
            //>=	Greater or equal	a >= b
            //<=	Less or equal	a <= b

            //👉 Always returns bool (true or false).

//3. Logical Operators

            //Used for combining conditions.

            //Operator	Meaning	Example
            //&&	Logical AND	(a > 0 && b > 0)
            //||	Logical OR	(a > 0 || b > 0)
            //!	Logical NOT	!(a > 0)

            //⚡ Rule:

            //&& and || are short-circuit operators → second condition checked only if needed.

//4. Assignment Operators

            //Used for assigning values.

            //Operator	Meaning	Example
            //=	Assign	x = 10
            //+=	Add and assign	x += 5 → x = x + 5
            //-=	Subtract and assign	x -= 5
            //*=	Multiply and assign	x *= 5
            ///=	Divide and assign	x /= 5
            //%=	Modulus and assign	x %= 5

//5. Unary Operators

            //Work on a single operand.

            //Operator	Meaning	Example
            //+	Unary plus (no effect)	+a
            //-	Negation	-a
            //++	Increment	a++ or ++a
            //--	Decrement	a-- or --a
            //!	Logical NOT	!true

            //⚡ Rule:

            //a++(post - increment → first use then increase)

            //++a(pre - increment → first increase then use)

//6.Bitwise Operators

            //Work on bits (0 and 1).

            //Operator	Meaning	Example
            //&	Bitwise AND	a & b
            //|	Bitwise OR	a | b
            //^	Bitwise XOR	a ^ b
            //~	Bitwise NOT	~a
            //<<	Left shift	a << 2
            //>>	Right shift	a >> 2

            //⚡ Works only on integral types (int, byte, long...).

//7. Conditional (Ternary) Operator

            //Short-hand for if-else.

            //string result = (a > b) ? "A is big" : "B is big";

            //8.Null - Coalescing Operators

            //For handling null values.

            //Operator	Meaning	Example
            //??	Returns right if left is null	name = input ?? "Guest";
            //??= Assigns right if left is null	name ??= "Guest";

//9.Type Operators

            //is → Checks type

            //as → Safe type casting

            //typeof → Returns Type object

            //sizeof → Returns size in bytes (unsafe context)


//10.Other Special Operators

            //new → Create object

            //=> → Lambda operator

            //checked / unchecked → For overflow checking

            //await → Asynchronous programming

            //:: → Alias qualifier

            //[] → Array indexing

            //. → Member access

            //-> → Pointer member access (unsafe code)


using System;

public class Operators
{

    public static void Main(string[] args)
    {

        Console.WriteLine("=== Arithmetic Operators ===");
        int a = 10, b = 3;
        Console.WriteLine($"a + b = {a + b}");
        Console.WriteLine($"a - b = {a - b}");
        Console.WriteLine($"a * b = {a * b}");
        Console.WriteLine($"a / b = {a / b}");
        Console.WriteLine($"a % b = {a % b}");

        Console.WriteLine("\n=== Relational Operators ===");
        Console.WriteLine($"a == b: {a == b}");
        Console.WriteLine($"a != b: {a != b}");
        Console.WriteLine($"a > b: {a > b}");
        Console.WriteLine($"a < b: {a < b}");
        Console.WriteLine($"a >= b: {a >= b}");
        Console.WriteLine($"a <= b: {a <= b}");

        Console.WriteLine("\n=== Logical Operators ===");
        bool x = true, y = false;
        Console.WriteLine($"x && y: {x && y}");
        Console.WriteLine($"x || y: {x || y}");
        Console.WriteLine($"!x: {!x}");

        Console.WriteLine("\n=== Assignment Operators ===");
        int c = 10;
        Console.WriteLine($"c = {c}");
        c += 5; Console.WriteLine($"c += 5: {c}");
        c -= 3; Console.WriteLine($"c -= 3: {c}");
        c *= 2; Console.WriteLine($"c *= 2: {c}");
        c /= 4; Console.WriteLine($"c /= 4: {c}");
        c %= 5; Console.WriteLine($"c %= 5: {c}");

        Console.WriteLine("\n=== Unary Operators ===");
        int d = 5;
        Console.WriteLine($"+d: {+d}");
        Console.WriteLine($"-d: {-d}");
        Console.WriteLine($"d++: {d++} (after: {d})");
        Console.WriteLine($"++d: {++d}");
        Console.WriteLine($"--d: {--d}");
        Console.WriteLine($"!false: {!false}");

        Console.WriteLine("\n=== Bitwise Operators ===");
        int e = 5, f = 3; // binary 0101 & 0011
        Console.WriteLine($"e & f = {e & f}");
        Console.WriteLine($"e | f = {e | f}");
        Console.WriteLine($"e ^ f = {e ^ f}");
        Console.WriteLine($"~e = {~e}");
        Console.WriteLine($"e << 1 = {e << 1}");
        Console.WriteLine($"e >> 1 = {e >> 1}");

        Console.WriteLine("\n=== Ternary Operator ===");
        string result = (a > b) ? "a is greater" : "b is greater";
        Console.WriteLine($"(a > b) ? ... : ... -> {result}");

        Console.WriteLine("\n=== Null-Coalescing Operators ===");
        string name = null;
        Console.WriteLine($"name ?? \"Guest\" = {name ?? "Guest"}");
        string city = null;
        city ??= "Chennai";
        Console.WriteLine($"city ??= \"Chennai\" => {city}");

        Console.WriteLine("\n=== Type Operators ===");
        object obj = "Hello";
        Console.WriteLine($"obj is string: {obj is string}");
        string s = obj as string;
        Console.WriteLine($"obj as string: {s}");
        Console.WriteLine($"typeof(int): {typeof(int)}");
        //unsafe
        //{
          //  Console.WriteLine($"sizeof(int): {sizeof(int)} bytes");
        //}

        Console.WriteLine("\n=== Special Operators ===");
        int[] arr = { 1, 2, 3 };
        Console.WriteLine($"Array element arr[0] = {arr[0]}");

        //Person p = new Person();
        //Console.WriteLine($"Member access (p.Name): {p.Name}");

        Func<int, int> square = n => n * n;
        Console.WriteLine($"=> Lambda: square(5) = {square(5)}");

        Console.WriteLine("\n=== Program Finished ===");
    }
}

//🌟 Thanglish Line

//👉 "Operators na variables mela operations panna use panra special symbols da."