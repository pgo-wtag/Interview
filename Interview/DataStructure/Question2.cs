using System;
using System.Collections.Generic;

public class Question2
{
    /*
     * Write a C# method that accepts a List<string?> of names and returns a List<string> 
     * containing only the names that appear more than 2 times in the input list.
     */
    public static void Main()
    {
        List<string?> names = AddingNames();
        
        // TODO: Implement the query and return the list of names appearing > 2 times.
    }

    public static List<string?> AddingNames()
    {
        return [
            null,
            "John",
            "Paul",
            "Sam",
            "Dora",
            "John",
            "Paul",
            "Smith",
            "John",
            "Paul"
        ];
    }
}