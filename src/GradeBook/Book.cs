// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook;

public abstract class Book(string name) : NamedObject(name), IBook
{
    public abstract event GradeAddedDelegate GradeAdded;

    public abstract void AddGrade(double grade);

    public abstract Statistics GetStatistics();

    public virtual void PrintStatistics()
    {
        var stats = GetStatistics();

        Console.WriteLine($"Statistics for {Name}:");
        Console.WriteLine($"  Highest: {stats.Highest:F2}");
        Console.WriteLine($"  Lowest:  {stats.Lowest:F2}");
        Console.WriteLine($"  Average: {stats.Average:F2}");
        Console.WriteLine($"  Letter:  {stats.Letter}");
    }
}
