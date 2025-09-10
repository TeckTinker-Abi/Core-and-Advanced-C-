
									//Arrays in C#
//🔹 Definition

	//An Array in C# is a collection of fixed-size elements of the same type stored in contiguous memory locations.
	//It allows storing multiple values under a single variable name.

	//👉 Thanglish Line:
	//Array - na oru variable-la multiple values store panna use pannuvanga, same type values dhaan irukanum.

//🔹 Rules of Arrays in C#

	//Same Data Type → All elements must be of the same type (int, string, double, etc.).

	//Fixed Size → Once created, the size of the array cannot be changed.

	//Index-based → Accessed using zero-based indexing(starts from 0).

	//Stored in Heap → Array objects are reference types and stored in heap memory.

	//Default Values → Elements get default values (int → 0, bool → false, string → null).

	//Length Property → Use array.Length to find number of elements.

	//Bounds Checking → Accessing outside index throws IndexOutOfRangeException.

	//👉 Thanglish Line:
	//Array oda size fixed, index 0-la start aagum, wrong index kudutha error varum.

//🔹 Declaring Arrays

	//// Declaration
	//int[] numbers;

	//// Initialization with size
	//numbers = new int[5];  // size fixed

	//// Declaration + Initialization
	//int[] marks = new int[5] { 10, 20, 30, 40, 50 };

	//// Without specifying size
	//string[] fruits = { "Apple", "Banana", "Mango" };


	//👉 Thanglish Line:
	//Array declare panna size fix panna vendiyadhu illa na values kuduthu declare pannalam.



using System;

public class Array 
{
	public void Main()
	{
        int[] marks = new int[5] { 10, 20, 30, 40, 50 };
		Console.WriteLine(marks[0]);
		Console.WriteLine(marks[1]);

        int[] arr = new int[10];
		for (int i = 0; i < arr.Length; i++)
		{
			arr[i] = i;
		}

		for (int i = 0; i < arr.Length; i++)
		{
			Console.WriteLine(arr[i]);
		}

	}
}

//https://chatgpt.com/share/68c0e630-23a4-800d-be28-bee08d133312
