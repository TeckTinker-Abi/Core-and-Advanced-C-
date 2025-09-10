
                                //Scopes in C#

//Definition:
        //Scope defines the region of the program where a variable/method/object can be accessed.
        //👉 Thanglish: Scope na enga use panna mudiyum nu solludhu.

//🔸 Types of Scopes
    //1. Block Scope

        //Variable declared inside { } only works within that block.

        //Outside block la access panna mudiyathu.

        //Nested block ku outer block variables visible, but outer block ku inner variables visible illa.

        //👉 Thanglish: Block la declare pannina variable, block ku veliya poi kidaikathu.

    //2. Method Scope (Local Scope)

        //Method ku ulla declare pannina variables, andha method ku mattum thaan use panna mudiyum.

        //Innum oru method la direct ah access panna mudiyathu.

        //👉 Thanglish: Method la declare panna variable, andha method ku mattum thaan work aagum.

    //3. Class Scope (Field / Instance Scope)

        //Class level la declare pannina variables (fields) ellaa methods um access pannalam.

        //Access modifier decide pannum (private, public etc).

        //👉 Thanglish: Class level la declare panna variable ellaa methods um use pannalam.

    //4. Static Scope

        //static keyword use pannina variables, ellaa objects um share pannum.

        //Oru copy thaan irukkum.

        //👉 Thanglish: Static variable na oru class ku oru copy thaan irukkum, ellaa object um adhe share pannum.

    //5. Namespace Scope

        //Namespace ku ulla ellaa classes and members um access pannalam.

        //Veliya irunthu access panna using keyword use panna vendum.

        //👉 Thanglish: Namespace la declare pannina class/ variable, andha namespace ku ulla ellaarukum use aagum.

    //6. Global Scope

        //global using (C# 10 la introduce pannathu).

        //Whole project la thaan automatically accessible irukkum.

        //👉 Thanglish: Global scope na, oru project la full ah accessible irukkum.

    //🔹 Scope Lifetime Rules

        //Local variables → Method call mudinja udane destroy aagum.

        //Class fields → Object create panna create aagum, object destroy panna destroy aagum.

        //Static variables → Program start la oru thadava create aagum, program mudiyum varaikkum irukkum.

        //Global variables → Project lifetime la full ah irukkum.

        //👉 Thanglish: Scope solludhu enga use panna mudiyum, Lifetime solludhu evlo neram alive ah irukkum.

using System;

namespace ScopeExample
{
    class Program
    {
        // 🔹 Class Scope (Field / Instance Scope)
        string instanceName = "Abi";

        // 🔹 Static Scope
        static int counter = 0;

        static void Main(string[] args)
        {
            // 🔹 Block Scope
            int x = 10;
            {
                int y = 20;
                Console.WriteLine("Block Scope - x: " + x);
                Console.WriteLine("Block Scope - y: " + y);
            }
            // Console.WriteLine(y); // ❌ Error (y not accessible here)

            // 🔹 Method Scope
            Program p = new Program();
            p.ShowMethodScope();

            // 🔹 Class Scope usage
            p.PrintName();

            // 🔹 Static Scope usage
            Program.IncrementCounter();
            Program.IncrementCounter();

            // 🔹 Namespace Scope
            TestNamespaceClass.Display();

            Console.ReadLine();
        }

        void ShowMethodScope()
        {
            int z = 30; // Local variable (Method Scope)
            Console.WriteLine("Method Scope - z: " + z);
        }

        void PrintName()
        {
            Console.WriteLine("Class Scope - instanceName: " + instanceName);
        }

        static void IncrementCounter()
        {
            counter++;
            Console.WriteLine("Static Scope - counter: " + counter);
        }
    }

    // 🔹 Namespace Scope
    class TestNamespaceClass
    {
        public static void Display()
        {
            Console.WriteLine("Namespace Scope - Accessible inside namespace");
        }
    }
}
