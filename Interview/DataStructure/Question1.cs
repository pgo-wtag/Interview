using System;
using System.Collections.Generic;

public class Question1
{
    /*
     * Find all the names that start with the letter 'j/J', Male, and the age above 18, 
     * and return the names in uppercase.
     */
    public static void Main()
    {
        List<Person> people = PopulateNames();
        
        // TODO: Implement the query and print the result
    }

    public static List<Person> PopulateNames()
    {
        return new List<Person>
        {
            new("John", Gender.Male, 30),
            new("jane", Gender.Female, 25),
            new("Paul", Gender.Male, 10),
            new("jamile", Gender.Male, 19),
            new("jamie", Gender.Male, 10),
            new("Smith", Gender.Other, 30)
        };
    }
}

public record Person(string Name, Gender Gender, int Age)
{
}

public enum Gender
{
    Male,
    Female,
    Other
}