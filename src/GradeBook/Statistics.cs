// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook;

public class Statistics
{
    public double Average => Count == 0 ? 0.0 : Sum / Count;
    public double Highest { get; private set; } = double.MinValue;
    public double Lowest { get; private set; } = double.MaxValue;
    public double Sum { get; private set; }
    public int Count { get; private set; }

    public char Letter => Average switch
    {
        >= 90.0 => 'A',
        >= 80.0 => 'B',
        >= 70.0 => 'C',
        >= 60.0 => 'D',
        _ => 'F'
    };

    public void Add(double number)
    {
        Sum += number;
        Count += 1;
        Highest = Math.Max(number, Highest);
        Lowest = Math.Min(number, Lowest);
    }
}
