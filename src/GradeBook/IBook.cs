// Copyright (c) iXluda-Tech. All rights reserved.

namespace GradeBook;

public interface IBook
{
    void AddGrade(double grade);
    Statistics GetStatistics();
    string Name { get; }
    event GradeAddedDelegate GradeAdded;
}
