// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook;

public class InMemoryBook(string name) : Book(name)
{
    private readonly List<double> _grades = [];

    public override void AddGrade(double grade)
    {
        if (grade is >= 0 and <= 100)
        {
            _grades.Add(grade);
            GradeAdded?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            throw new ArgumentException($"Invalid {nameof(grade)}. Must be between 0 and 100.");
        }
    }

    public override Statistics GetStatistics()
    {
        var result = new Statistics();
        foreach (var grade in _grades)
        {
            result.Add(grade);
        }
        return result;
    }

    public override event GradeAddedDelegate? GradeAdded;
}
