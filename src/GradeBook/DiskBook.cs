// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook;

public class DiskBook(string name) : Book(name)
{
    public override event GradeAddedDelegate? GradeAdded;

    public override void AddGrade(double grade)
    {
        if (grade is < 0 or > 100)
        {
            throw new ArgumentException($"Invalid {nameof(grade)}. Must be between 0 and 100.");
        }

        using var writer = File.AppendText($"{Name}.txt");
        writer.WriteLine(grade);
        GradeAdded?.Invoke(this, EventArgs.Empty);
    }

    public override Statistics GetStatistics()
    {
        var result = new Statistics();

        if (!File.Exists($"{Name}.txt"))
        {
            return result;
        }

        using var reader = File.OpenText($"{Name}.txt");
        var line = reader.ReadLine();
        while (line != null)
        {
            if (double.TryParse(line, out var number))
            {
                result.Add(number);
            }
            line = reader.ReadLine();
        }

        return result;
    }
}
