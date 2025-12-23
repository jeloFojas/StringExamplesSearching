using System;

public class StringExamplesSearching
{
	public static void Main()
	{
		string mainString = "The quick brown fox jumps over the lazy dog.";
		string subString = "fox";
		string startString = "The";
		string endString = "dog.";
		string notFound = "cat";

		Console.WriteLine($"Main String: {mainString}");
		Console.WriteLine();

		// --- 1. .Contains() Example ---
		// Checks if a substring exists within the string. Returns a bool.
		Console.WriteLine($"--- .Contains() ---");
		bool containsFox = mainString.Contains(subString);
		bool containsCat = mainString.Contains(notFound);
		Console.WriteLine($"Does the string contain \"{subString}\"? {containsFox}"); // Output: True
		Console.WriteLine($"Does the string contain \"{notFound}\"? {containsCat}"); // Output: False
		Console.WriteLine();

		// --- 2. .IndexOf() Example ---
		// Returns the zero-based index of the first occurrence of a substring. 
		// Returns -1 if the substring is not found.
		Console.WriteLine($"--- .IndexOf() ---");
		int indexOfFox = mainString.IndexOf(subString);
		int indexOfCat = mainString.IndexOf(notFound);
		Console.WriteLine($"The index of \"{subString}\" is: {indexOfFox}"); // Output: 16
		Console.WriteLine($"The index of \"{notFound}\" is: {indexOfCat}"); // Output: -1
		Console.WriteLine();

		// --- 3. .StartsWith() Example ---
		// Checks if the string begins with a specified substring. Returns a bool.
		Console.WriteLine($"--- .StartsWith() ---");
		bool startsWithThe = mainString.StartsWith(startString);
		bool startsWithCat = mainString.StartsWith(notFound);
		Console.WriteLine($"Does the string start with \"{startString}\"? {startsWithThe}"); // Output: True
		Console.WriteLine($"Does the string start with \"{notFound}\"? {startsWithCat}"); // Output: False
		Console.WriteLine();

		// --- 4. .EndsWith() Example ---
		// Checks if the string ends with a specified substring. Returns a bool.
		Console.WriteLine($"--- .EndsWith() ---");
		bool endsWithDog = mainString.EndsWith(endString);
		bool endsWithCat = mainString.EndsWith(notFound);
		Console.WriteLine($"Does the string end with \"{endString}\"? {endsWithDog}"); // Output: True
		Console.WriteLine($"Does the string end with \"{notFound}\"? {endsWithCat}"); // Output: False
	}
}
