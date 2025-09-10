

										//In - Built Methods for Arrays in C#

//Arrays in C# are objects of System.Array class.
//That means they come with useful built-in methods.

//👉 Thanglish Line:
//C# array-ku lot of in-built methods iruku, easy-a manipulate panna use aagum.


//	🔹 Searching Methods

		//BinarySearch(array, value) → Searches element in a sorted array using binary search.

		//IndexOf(array, value) → Index of first occurrence.

		//LastIndexOf(array, value) → Index of last occurrence.

		//Find(array, predicate) → Finds first element that matches condition.

		//FindLast(array, predicate) → Finds last element that matches condition.

		//FindAll(array, predicate) → Returns all elements matching condition.

		//FindIndex(array, predicate) → Index of first match.

		//FindLastIndex(array, predicate) → Index of last match.

//🔹 Sorting Methods

		//Sort(array) → Sort ascending.

		//Sort(array, IComparer) → Sort with custom comparer.

		//Sort(array, index, length) → Sort a part of array.

		//Reverse(array) → Reverses order.

//🔹 Manipulation Methods

		//Clear(array, startIndex, length) → Clears elements (reset to default).

		//Resize(ref array, newSize) → Resizes array.

		//Copy(source, destination, length) → Copies elements to another array.

		//ConstrainedCopy(source, srcIndex, dest, destIndex, length) → Safe copy, throws exception if fails.

		//Clone() → Shallow copy (new array with same elements).

//🔹 Information Methods

		//GetLength(dimension) → Gets size of a dimension.

		//GetLongLength(dimension) → Long version of GetLength.

		//GetLowerBound(dimension) → Gets starting index (usually 0).

		//GetUpperBound(dimension) → Gets ending index of dimension.

		//GetValue(index) → Get value at index.

		//SetValue(value, index) → Set value at index.

		//Rank (property) → Number of dimensions.

		//Length (property) → Total number of elements.

		//LongLength (property) → Long integer total length.

//🔹 Other Advanced Methods

		//AsReadOnly(array) → Returns a read-only wrapper.

		//Exists(array, predicate) → Checks if any element satisfies condition.

		//TrueForAll(array, predicate) → Checks if all elements satisfy condition.

		//ForEach(array, action) → Executes action for each element.

		//ConvertAll(array, converter) → Converts elements to another type.

//👉 Thanglish Line:
//Na ippo cover pannadhu full complete list of in-built methods for Arrays in C#. Ithu romba helpful cheat sheet maari use pannalam.


using System;

public class Inbuilt_arr
{
	public void Main()
	{
        int[] numbers = { 50, 10, 40, 20, 30 };

        Console.WriteLine("Original: " + string.Join(", ", numbers));

        // 1. Sort
        Array.Sort(numbers);
        Console.WriteLine("Sorted: " + string.Join(", ", numbers));

        // 2. Reverse
        Array.Reverse(numbers);
        Console.WriteLine("Reversed: " + string.Join(", ", numbers));

        // 3. IndexOf & LastIndexOf
        int index = Array.IndexOf(numbers, 40);
        Console.WriteLine("IndexOf 40: " + index);

        int lastIndex = Array.LastIndexOf(numbers, 40);
        Console.WriteLine("LastIndexOf 40: " + lastIndex);

        // 4. Find & FindLast
        int firstAbove20 = Array.Find(numbers, x => x > 20);
        Console.WriteLine("First > 20: " + firstAbove20);

        int lastAbove20 = Array.FindLast(numbers, x => x > 20);
        Console.WriteLine("Last > 20: " + lastAbove20);

        // 5. FindAll
        int[] evens = Array.FindAll(numbers, x => x % 2 == 0);
        Console.WriteLine("Even numbers: " + string.Join(", ", evens));

        // 6. FindIndex & FindLastIndex
        int findIndex = Array.FindIndex(numbers, x => x == 30);
        Console.WriteLine("FindIndex of 30: " + findIndex);

        int findLastIndex = Array.FindLastIndex(numbers, x => x == 30);
        Console.WriteLine("FindLastIndex of 30: " + findLastIndex);

        // 7. BinarySearch (requires sorted array)
        Array.Sort(numbers);
        int pos = Array.BinarySearch(numbers, 20);
        Console.WriteLine("BinarySearch 20: index " + pos);

        // 8. Clear
        Array.Clear(numbers, 0, 2);
        Console.WriteLine("After Clear first 2: " + string.Join(", ", numbers));

        // 9. Resize
        Array.Resize(ref numbers, 7);
        Console.WriteLine("After Resize: " + string.Join(", ", numbers));

        // 10. Copy & ConstrainedCopy
        int[] copy = new int[5];
        Array.Copy(numbers, copy, 5);
        Console.WriteLine("Copied Array: " + string.Join(", ", copy));

        int[] copy2 = new int[5];
        Array.ConstrainedCopy(numbers, 0, copy2, 0, 5);
        Console.WriteLine("ConstrainedCopy: " + string.Join(", ", copy2));

        // 11. Clone
        int[] clone = (int[])numbers.Clone();
        Console.WriteLine("Cloned Array: " + string.Join(", ", clone));

        // 12. Exists & TrueForAll
        bool hasEven = Array.Exists(numbers, x => x % 2 == 0);
        Console.WriteLine("Has Even? " + hasEven);

        bool allPositive = Array.TrueForAll(numbers, x => x >= 0);
        Console.WriteLine("All Positive? " + allPositive);

        // 13. ForEach
        Console.Write("ForEach Print: ");
        Array.ForEach(numbers, x => Console.Write(x + " "));
        Console.WriteLine();

        // 14. ConvertAll (int -> string)
        string[] stringArr = Array.ConvertAll(numbers, x => "Num:" + x);
        Console.WriteLine("ConvertAll: " + string.Join(", ", stringArr));

        // 15. Info methods
        Console.WriteLine("Length: " + numbers.Length);
        Console.WriteLine("Rank (dimensions): " + numbers.Rank);
        Console.WriteLine("GetLowerBound: " + numbers.GetLowerBound(0));
        Console.WriteLine("GetUpperBound: " + numbers.GetUpperBound(0));
    }
}
