// Copyright (c) iXluda-Tech. All rights reserved.

using GradeBook;

Console.WriteLine("Welcome to the GradeBook Application by iXluda-Tech!");

var bookName = args.Length > 0 ? args[0] : "DefaultBook";
IBook book = new DiskBook(bookName);
book.GradeAdded += OnGradeAdded;

EnterGrades(book);

book.PrintStatistics();

void EnterGrades(IBook book)
{
    while (true)
    {
        Console.WriteLine($"Enter a grade for {book.Name} (0-100), or 'q' to see results:");
        var input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input) || input.Equals("q", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        try
        {
            var grade = double.Parse(input);
            book.AddGrade(grade);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Error: Invalid input format. Please enter a number.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An unexpected error occurred: {ex.Message}");
        }
    }
}

void OnGradeAdded(object sender, EventArgs args)
{
    Console.WriteLine("Grade successfully recorded.");
}
