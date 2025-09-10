

                            //Storage Locations of Variables in C#

//In C#, variables can be stored in 3 main memory locations:

        //1. Stack

             //What is it?
                //A small, fast memory area where method calls and local variables live.

            //What goes here?

                //Local variables (inside methods)

                //Value types (int, bool, char, struct, enum)

            //How it works?

                //Last In First Out (LIFO) principle

                //Memory automatically released when the method ends

                //Speed → Very fast

                //Lifetime → Only until the method runs

            //👉 Thanglish:
                
                //Stack na oru small dabba shelf maari, unga local dabba (variable) temporary ah vekkum. Method mudinja udane clean pannidum.

        //2. Heap

            //What is it?
                    //A large memory area used for objects and reference types.

            //What goes here?

                    //Reference types (string, object, class, interface, array, dynamic)

                    //When you use new keyword, memory comes from heap

            //How it works?

                    //Managed by Garbage Collector (GC)

                    //Slower than stack (because GC checks and clears)

                    //Lifetime → Until no reference exists

            //👉 Thanglish:
                    //Heap na oru periya warehouse maari. Reference dabba (s) stack la irukkum, aana actual object (student details) heap la store aagum. Garbage Collector kedaicha dabba clean pannidum.

        //3. Static Memory (Data Segment)

            //What is it?
                    //Special memory area for static variables and constants.

            //What goes here?

                    //static variables

                    //const values

                    //readonly fields (if declared static)

            //How it works?

                    //Shared across the whole application

                    //Lives as long as the application runs


            //👉 Thanglish:
                    //Static memory na oru common dabba maari. Oru class ku evlo objects create pannaalum, static dabba oru thadava than irukkum, ellarum share pannuvanga.

using System;

public class Three_Locations
{
	public static void Main(string[] args)
	{
        Test();

    }
    static void Test()
    {
        int x = 10;  // stored in Stack
        bool flag = true; // stored in Stack
        Console.WriteLine(x);
    }
}

class Student
{
    public string Name;
    void Test()
    {
        Student s = new Student(); // 's' reference in Stack, object in Heap
        s.Name = "Abishek";
    }
}

class Counter
{
    public static int Count = 0; // stored in Static memory
}

